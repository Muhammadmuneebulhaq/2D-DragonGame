using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class NewBehaviourScript : MonoBehaviour
{
    public DragonMovement playerMovement;
    private float coolDownTimer;
    public float attackCoolDown;
    private Animator animator;
    public GameObject firepoint;
    public GameObject fireballPrefab;
    public AudioClip fireballThrowSound;
    // Optional: reference to a FireballPool component (assign in Inspector)
    public FireballPool fireballPool;

    private void Start()
    {
        playerMovement = GetComponent<DragonMovement>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && playerMovement.canAttack() && coolDownTimer > attackCoolDown)
        {
            attack();
            coolDownTimer = 0;
        }
        coolDownTimer += Time.deltaTime;

    }
    public void attack(){
        animator.SetTrigger("attack");
        GameObject fireballInstantiated = null;
        if (fireballPool != null)
        {
            fireballInstantiated = fireballPool.GetPooledObject();
            if (fireballInstantiated != null)
            {
                fireballInstantiated.transform.position = firepoint.transform.position;
                fireballInstantiated.transform.rotation = Quaternion.identity;
                fireballInstantiated.SetActive(true);
            }
            else
            {
                // Fixed-size pool exhausted: skip firing (or you can play a 'dry' sound)
                return;
            }
        }
        else
        {
            // no pool assigned: fallback to Instantiate
            fireballInstantiated = GameObject.Instantiate(fireballPrefab, firepoint.transform.position, Quaternion.identity);
        }
        Projectile proj = fireballInstantiated.GetComponent<Projectile>();
        if (proj != null) proj.SetDirection(transform.localScale.x);
        if (fireballThrowSound != null)
        {
            AudioSource.PlayClipAtPoint(fireballThrowSound, firepoint.transform.position);
        }
    }
}
