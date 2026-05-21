using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    public float movementSpeed = 5f;
    private Animator animator;
    private float direction;
    public AudioClip fireballExplodeSound;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(movementSpeed*Time.deltaTime *direction, 0, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision){
        animator.SetTrigger("explode");
        if (fireballExplodeSound != null)
        {
            AudioSource.PlayClipAtPoint(fireballExplodeSound, transform.position);
        }
        
    }

    public void SetDirection(float _direction){
        direction = _direction;
        float localScaleX = transform.localScale.x;
        if(Mathf.Sign(localScaleX) != Mathf.Sign(_direction)){
            localScaleX = -localScaleX;
        }
        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
        
    }

    // Called by animation event at the end of explode animation
    public void onDestroy(){
        // For pooling: deactivate instead of destroying
        Deactivate();
    }

    public void Deactivate()
    {
        // reset animator state so next reuse starts clean
        if (animator != null)
        {
            animator.ResetTrigger("explode");
            animator.Rebind();
            animator.Update(0f);
        }
        // deactivate the GameObject so the pool can reuse it
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        // When activated from pool, ensure animator is in its default state
        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }
    }
}
