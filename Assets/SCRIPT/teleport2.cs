using UnityEngine;
using UnityEngine.InputSystem;

public class teleport2 : MonoBehaviour
{
    public camerafollow cam;
    public PlayerInput playerInput;
    public SpriteRenderer playerSprite;
    public MonoBehaviour playerMovement;
    public Rigidbody2D playerRb;
    public PlayerInput player2Input;
    public SpriteRenderer player2Sprite;
    public MonoBehaviour player2Movement;
    public Rigidbody2D player2Rb;
    public GameObject cutscene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == playerInput.gameObject)
        {
            other.transform.position = new Vector3(-42.3f, 19.4f, 0f);
            player2Input.transform.position = new Vector3(-42.3f, 19.4f, 0f);
            cam.floorY = 10.72f;
           
            
            playerInput.enabled = false;
            playerMovement.enabled = false;
            playerSprite.enabled = false;
            playerRb.simulated = false;

            player2Input.enabled = false;
            player2Movement.enabled = false;
            player2Sprite.enabled = false;
            player2Rb.simulated = false;
            cutscene.SetActive(true);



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