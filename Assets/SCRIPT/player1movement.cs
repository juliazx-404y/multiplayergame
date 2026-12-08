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
    public BoxCollider2D pullRange;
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
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
    }

    //jump
    public void OnJump(InputValue input)
    {
        float jumpStatus = input.Get<float>();
        if(jumpStatus > float.Epsilon)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.attachedRigidbody == player2)
        {
            if (canPull == true)
            {
                player2.position = rb.position + new Vector2(1.5f, 0f);
                player2.linearVelocity = Vector2.zero;
                canPull = false;
                pullRange.enabled = false;
            }

        }
    }
    public void OnPull (InputValue input)
    {
        if (input.isPressed)
        {
            canPull = true;
            pullRange.enabled = true;
        }
    }

}