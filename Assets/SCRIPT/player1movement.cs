using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class player1movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Rigidbody2D rb;
    private float move;
    private int jumpCount = 0;
    public Rigidbody2D player2;
    public bool canPull = false;
    public CircleCollider2D pullRange;
    bool isGrounded = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        pullRange.enabled = false;
    }

    // Update is called once per frame
    
    void Update()
    {
        GetComponent<Animator>().SetBool("runing", move != 0);
    }
        //walk
        public void OnMove(InputValue input)
    {
        move = input.Get<float>();
        if (move < 0)
        {
            transform.localScale = new Vector3(-0.62157023f, 0.627785861f, 0.62157023f);
        }
        else if (move > 0)
        {
            transform.localScale = new Vector3(0.62157023f, 0.627785861f, 0.62157023f);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
    }

    //jump
    public void OnJump(InputValue input)
    {
        float jumpStatus = input.Get<float>();

        if (jumpStatus > float.Epsilon && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }
    void OnCollisionStay2D(Collision2D other)
    {
        foreach (ContactPoint2D contact in other.contacts)
        {
            if (contact.normal.y > 0.5f && rb.linearVelocity.y <= 0.1f)
            {
                isGrounded = true;
            }
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        isGrounded = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.attachedRigidbody == player2)
        {
            if (canPull == true)
            {
                player2.GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Animator>().SetTrigger("pull");
                canPull = false;
                pullRange.enabled = false;
            }

        }
    }
    public void OnPull(InputValue input)
    {

        if (input.isPressed)
        {
            canPull = true;
            pullRange.enabled = true;
        }
    }
    public void FinishPull()
    {
        player2.position = rb.position + new Vector2(1.5f, 0f);
        player2.linearVelocity = Vector2.zero;
        player2.GetComponent<SpriteRenderer>().enabled = true;
    }
    }

