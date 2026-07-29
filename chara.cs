using System;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class chara : MonoBehaviour
{

    private Rigidbody2D rb;
    private float speed = 5f;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Vector2 movement;

    private bool enemyInRange = false;
    private GameObject enemy;

    private float attackSpeed = 1f; // yarım saniyede bir vur
    private float attackCooldown = 5f;

    private string currentAnimation;

    void ChangeAnimation(string animation)
    {
        if (currentAnimation == animation)
        return;

        currentAnimation = animation;
        animator.Play(animation);
    
    }

    void AnimationHandler()
    {
        if (movement.x < 0)
        {
            spriteRenderer.flipX = true;
            ChangeAnimation("walkside");
        }
        else if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
            ChangeAnimation("walkside");
        }
        else if (movement.y > 0)
        {
            spriteRenderer.flipX = false;
            ChangeAnimation("walkup");
        }
        else if (movement.y < 0)
        {
            spriteRenderer.flipX = false;
            ChangeAnimation("walkdown");
        }
        else
        {
            
            ChangeAnimation("idle");
        }
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
      

        if (Input.GetKey(KeyCode.Space))
        {
            ChangeAnimation("attackcrucifix");
            movement = Vector2.zero;
            if (enemyInRange && Time.time >= attackCooldown)
            {
                attackCooldown = Time.time + attackSpeed;

                Debug.Log(enemy.name + " is in range!");
                if (enemy.CompareTag("enemy"))
                {
                    enemyHandler enemyScript = enemy.GetComponent<enemyHandler>();
                    if (enemyScript != null)
                    {
                        enemyScript.TakeDamage(10);
                    }
                }
                else if (enemy.CompareTag("items"))
                {
                    itemHandler itemScript = enemy.GetComponent<itemHandler>();
                    if (itemScript != null)
                    {
                        itemScript.TakeDamage(40);
                    }
                }
            }

        }
        else
        {
            AnimationHandler(); 
        }

    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
        
    }


    //triggers

     void OnTriggerStay2D(Collider2D other)
    {
        if  (other.tag == "enemy" || other.tag == "items")
        {
            enemyInRange = true;
            enemy = other.gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if  (other.tag == "enemy" || other.tag == "items")
        {
            enemyInRange = false;
            enemy = null;
        }
    }
}
