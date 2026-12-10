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

    public Animator anim1;
    public Animator anim2;

    public RuntimeAnimatorController controller1;
    public RuntimeAnimatorController controller2;

    public Transform stopPoint1;
    public Transform stopPoint2;
    public float speed = 3f;

    bool started = false;
    bool started2 = false;
    bool arrived1 = false;
    bool arrived2= false;
    bool holding = false;
    float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter2D(Collider2D other)
    {
        if (started == false && other.attachedRigidbody == playerRb)
        {
            playerInput.transform.position = new Vector3(-42.3f, 19.4f, 0f);
            player2Input.transform.position = new Vector3(-42.3f, 19.4f, 0f);
           
            cam.floorY = 21.6f;
           
            //guanbiwanjiacaozuo
            playerInput.enabled = false;
            playerMovement.enabled = false;
             playerRb.simulated = false;

            player2Input.enabled = false;
            player2Movement.enabled = false;
            player2Rb.simulated = false;
            //1showup2not
            playerSprite.enabled =true;
            player2Sprite.enabled = false;
            //1ani
            anim1.runtimeAnimatorController = controller1;
            anim1.Play("Walk", 0, 0f);
            started = true;




        }
    }

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
        if(started == false)
                return;
        timer += Time.deltaTime;

        //1walk
        if (arrived1 == false)
        {
            arrived1 = WalkTo(playerInput.transform, stopPoint1);
            if (arrived1)
                anim1.SetTrigger("Arrived");
        }
            //2showup
            if(timer >=4f&& started2 == false)
            {
                anim2.runtimeAnimatorController = controller2;
                anim2.Play("walk", 0, 0f);
                player2Sprite.enabled = true;
                started2 = true;
            }
            if(started2 && arrived2 ==false)
            {
                    arrived2 = WalkTo(player2Input.transform, stopPoint2);
                    if (arrived2)
                        anim2.SetTrigger("Arrived");
                }
            if(arrived1 && arrived2 && !holding)
            {
                if(Ready(anim1)&&Ready(anim2))
                {
                    anim1.SetTrigger("Hold");
                    anim2.SetTrigger("Hold");
                    holding = true;
                }
            }
            }
        bool WalkTo(Transform player, Transform target)
        {
            Vector3 pos = player.position;
            pos.x = Mathf.MoveTowards(pos.x,target.position.x, speed * Time.deltaTime);
            player.position = pos;
            return pos.x == target.position.x;
        }
        bool Ready(Animator anim)
        {
            return 
                anim.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Stop")
                && anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f
                && !anim.IsInTransition(0);
        }
        }
    

