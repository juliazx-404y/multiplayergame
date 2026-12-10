using UnityEngine;

public class teleport2 : MonoBehaviour
{
    public camerafollow cam;
    public PlayerInput playerInput;
    public SpriteRenderer playerSprite;
    public MonoBehaviour playerMovement;
    public Rigidbody2D playerRb;
    public GameObject cutsene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == playerInput.gameObject)
        {
            other.transform.position = new Vector3(-42.3f, 19.4f, 0f);
            cam.floorY = 10.72f;
            playerInput.enabled = false;
            playerMovement.enabled = false;
            playerMovement.enabled = false;


        }
    }

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    
}