using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonMovement : MonoBehaviour
{
    public float movementSpeed;
    public float jumpSpeed;
    private Rigidbody2D body;
    private float horizontalInput;
    public Animator animator;
    private BoxCollider2D boxCollider; // player collider
    public LayerMask groundLayer;
    public bool canMove = true;
    public GameObject respawnPoint;
    private bool isCrouching = false;
    public float crouchSpeed = 5f; // Slower speed while crouching, adjust as needed
    private Vector2 originalColliderSize; // To store normal size
    private Vector2 originalColliderOffset;
    private Vector2 crouchColliderSize ; 
    private Vector2 crouchColliderOffset; // Adjust downward
    // Fly-kick configuration
    public float flyKickForce = 10f; // horizontal impulse force
    public float flyKickDuration = 0.5f; // how long the kick state lasts
    public float flyKickCooldown = 0.25f; // cooldown before next kick
    private bool isFlyKicking = false;
    private float flyKickTimer = 0f;
    private float flyKickCooldownTimer = 0f;
    private bool facingRight = true;
    // Audio
    public AudioClip jumpSound;
    // Fall / dizzy configuration
    public float fallDamageThreshold = 3f; // vertical distance that causes dizzy on landing
    public float dizzyDuration = 2f; // seconds to stay dizzy
    private bool isDizzy = false;
    private float dizzyTimer = 0f;
    private float fallStartY = 0f;
    private bool wasGrounded = true;
    // Wall-jump configuration
    public LayerMask wallLayer; // assign in inspector the layer(s) considered 'wall'
    public float wallCheckDistance = 0.1f; // how far to check for wall contact
    public float wallJumpForceX = 6f; // horizontal force applied when wall-jumping
    public float wallJumpForceY = 8f; // vertical force applied when wall-jumping
 

    // Start is called before the first frame update
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        originalColliderSize = boxCollider.size;
        originalColliderOffset = boxCollider.offset;
        crouchColliderSize = new Vector2(boxCollider.size.x, boxCollider.size.y / 2); // Half height
        crouchColliderOffset = new Vector2(boxCollider.offset.x, boxCollider.offset.y - boxCollider.size.y / 4); // Adjust downward
        
        // Ensure the dragon can move when spawned in a new scene
        canMove = true;
    }
    
    private void StartFlyKick()
    {
        isFlyKicking = true;
        flyKickTimer = flyKickDuration;
        flyKickCooldownTimer = flyKickCooldown;
        // trigger animator transition (make sure you have a Trigger named 'FlyKick')
        animator.SetTrigger("FlyKick");
        float direction = facingRight ? 1f : -1f;
        // apply a horizontal impulse for the kick
        body.AddForce(new Vector2(direction * flyKickForce, 0f), ForceMode2D.Impulse);
    }

    private void EndFlyKick()
    {
        // End by default (timer). If you prefer animation-driven end, call OnFlyKickAnimationComplete from an animation event.
        OnFlyKickAnimationComplete();
    }

    // Public method you can call from an animation event at the end of the fly-kick clip.
    // This will clear the fly-kick state and force the animator back to the Idle state immediately.
    public void OnFlyKickAnimationComplete()
    {
        isFlyKicking = false;
        // Force the Animator to the Idle state so it returns immediately.
        // Make sure your idle state is named exactly "Idle" in the Animator, or change this string accordingly.
        if (animator != null)
        {
            animator.Play("idleAnimation", 0, 0f);
        }
    }

    // Update is called once per frame
    void Update()
    {   
        // always run Update so dizzy timer can tick; otherwise block when not allowed
        if (!canMove && !isDizzy) return;

        // ground/landing tracking for fall detection
        bool grounded = isGrounded();
        if (wasGrounded && !grounded)
        {
            // left ground, record height
            fallStartY = transform.position.y;
        }
        if (!wasGrounded && grounded)
        {
            // landed, check fall distance
            float fallDistance = fallStartY - transform.position.y;
            if (fallDistance > fallDamageThreshold)
            {
                TriggerDizzy();
            }
        }
        wasGrounded = grounded;

        // if dizzy, tick the timer and block inputs
        if (isDizzy)
        {
            dizzyTimer -= Time.deltaTime;
            if (dizzyTimer <= 0f) EndDizzy();
            return;
        }

        horizontalInput = Input.GetAxis("Horizontal");
        // choose speed based on crouch state
        float speed = isCrouching ? crouchSpeed : movementSpeed;
    // Don't let normal movement override a fly-kick in progress
    if (!isFlyKicking)
    {
        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);
    }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump();
        }
        // Only allow facing changes when not fly-kicking
        if (!isFlyKicking)
        {
            if (horizontalInput > 0.01f){
                transform.localScale = Vector3.one;
                facingRight = true;
            }
            else if (horizontalInput < -0.01f){
                transform.localScale = new Vector3(-1,1,1);
                facingRight = false;
            }
        }
    
        // drive animations: speed blend and grounded/jump states
        if (!isFlyKicking)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetBool("walk", horizontalInput!=0);
        }
        else
        {
            animator.SetFloat("Speed", 0f);
            animator.SetBool("walk", false);
        }
        animator.SetBool("jump", !isGrounded());

        // decrement cooldown timer
        if (flyKickCooldownTimer > 0f) flyKickCooldownTimer -= Time.deltaTime;

        // Fly-kick input: X to perform a forward kick (works on ground or air)
        if (Input.GetKeyDown(KeyCode.X) && !isFlyKicking && flyKickCooldownTimer <= 0f)
        {
            StartFlyKick();
        }

        // update fly-kick timer
        if (isFlyKicking)
        {
            flyKickTimer -= Time.deltaTime;
            if (flyKickTimer <= 0f)
            {
                EndFlyKick();
            }
        }

        // Crouch handling
        if (Input.GetKeyDown(KeyCode.C))
        {
            isCrouching = true;
            animator.SetBool("crouch", true);
            boxCollider.size = crouchColliderSize;
            boxCollider.offset = crouchColliderOffset;
        }
        if (Input.GetKeyUp(KeyCode.C))
        {
            isCrouching = false;
            animator.SetBool("crouch", false);
            boxCollider.size = originalColliderSize;
            boxCollider.offset = originalColliderOffset;
        }
    }
    public bool isGrounded(){
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center,
         boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    // Returns -1 if touching a wall on the left, 1 if touching on the right, 0 if none
    private int GetWallDirection()
    {
        // Use a small box cast to the left and right to detect walls
        RaycastHit2D hitLeft = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.left, wallCheckDistance, wallLayer);
        if (hitLeft.collider != null) return -1;
        RaycastHit2D hitRight = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.right, wallCheckDistance, wallLayer);
        if (hitRight.collider != null) return 1;
        return 0;
    }

    public void jump(){
        // Normal jump when grounded
        if (isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpSpeed);
            if (jumpSound != null)
            {
                AudioSource.PlayClipAtPoint(jumpSound, transform.position);
            }
            return;
        }
        // If not grounded, allow wall-jump when touching a wall
        int wallDir = GetWallDirection();
        if (wallDir != 0)
        {
            // push away from the wall: if touching left (wallDir=-1) push right (positive X)
            float horiz = -wallDir * wallJumpForceX;
            body.velocity = new Vector2(horiz, wallJumpForceY);
            if (jumpSound != null)
            {
                AudioSource.PlayClipAtPoint(jumpSound, transform.position);
            }
            // flip facing to the direction of motion
            facingRight = horiz > 0f;
            transform.localScale = facingRight ? Vector3.one : new Vector3(-1, 1, 1);
        }
    }

    private void TriggerDizzy()
    {
        if (isDizzy) return;
        isDizzy = true;
        dizzyTimer = dizzyDuration;
        // disable movement while dizzy
        canMove = false;
        // stop movement immediately
        if (body != null) body.velocity = Vector2.zero;
        // set animator bool 'Dizzy' to true - configure Animator to transition to dizzy animation
        if (animator != null)
        {
            animator.SetBool("Dizzy", true);
            // clear other params that may immediately force a different animation state
            animator.SetBool("walk", false);
            animator.SetBool("jump", false);
            animator.SetFloat("Speed", 0f);
            animator.ResetTrigger("FlyKick");
        }
    }

    private void EndDizzy()
    {
        isDizzy = false;
        canMove = true;
        // clear animator bool so it transitions back to idle
        animator.SetBool("Dizzy", false);
    }

    public bool canAttack(){
        return horizontalInput == 0;
    }

    private void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.tag == "Trap"){
            Death();
        }
    }
    public void Death(){
        animator.SetTrigger("death");
        body.isKinematic = true;
        canMove = false;
    }
    public void onDeathAnimationComplete(){
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
        StartCoroutine(respawn(1));
    }
    public IEnumerator respawn(float timeDelay){
        yield return new WaitForSeconds(timeDelay);
        transform.position = respawnPoint.transform.position;
        transform.Rotate(0,0,0);
        body.isKinematic = false;
        canMove = true;
        gameObject.GetComponent<SpriteRenderer>().enabled = true;
        animator.SetTrigger("reset");
    }
}
