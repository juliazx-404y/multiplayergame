using TMPro;
using System.Collections;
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
    bool inside1 = false;
    bool inside2 = false;
    bool arrived1 = false;
    bool arrived2 = false;
    bool holding = false;
    float timer = 0f;

    public Transform cameraEndPoint;
    public float endDelay = 3f;

    bool ending = false;

    public TextMeshProUGUI textPrefab;
    public RectTransform textParent;

    public float textInterval = 0.5f;
    public float minSize = 20f;
    public float maxSize = 60f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger)
            return;

        if (other.attachedRigidbody == playerRb)
            inside1 = true;

        if (other.attachedRigidbody == player2Rb)
            inside2 = true;

        // Both players inside
        if (started == false && inside1 && inside2)
        {
            started = true;

            StartCoroutine(ShowTexts());

            // Teleport
            playerInput.transform.position =
                new Vector3(-42.3f, 19.4f, 0f);

            player2Input.transform.position =
                new Vector3(-42.3f, 19.4f, 0f);

            cam.floorY = 21.6f;

            // Disable player controls
            playerInput.enabled = false;
            playerMovement.enabled = false;
            playerRb.simulated = false;

            player2Input.enabled = false;
            player2Movement.enabled = false;
            player2Rb.simulated = false;

            // Player1 appears
            playerSprite.enabled = true;
            player2Sprite.enabled = false;

            // Player1 animation
            anim1.runtimeAnimatorController = controller1;
            anim1.Play("Walk", 0, 0f);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.isTrigger)
            return;

        if (other.attachedRigidbody == playerRb)
            inside1 = false;

        if (other.attachedRigidbody == player2Rb)
            inside2 = false;
    }

    void Update()
    {
        if (started == false)
            return;

        timer += Time.deltaTime;

        // Player1 walks
        if (arrived1 == false)
        {
            arrived1 = WalkTo(
                playerInput.transform, stopPoint1);

            if (arrived1)
                anim1.SetTrigger("Arrived");
        }

        // Player2 appears after 4 seconds
        if (timer >= 4f && started2 == false)
        {
            anim2.runtimeAnimatorController = controller2;
            anim2.Play("Walk", 0, 0f);

            player2Sprite.enabled = true;
            started2 = true;
        }

        // Player2 walks
        if (started2 && arrived2 == false)
        {
            arrived2 = WalkTo(
                player2Input.transform, stopPoint2);

            if (arrived2)
                anim2.SetTrigger("Arrived");
        }

        // Hold hands
        if (arrived1 && arrived2 && !holding)
        {
            if (Ready(anim1) && Ready(anim2))
            {
                anim1.SetTrigger("Hold");
                anim2.SetTrigger("Hold");

                holding = true;
                StartCoroutine(Ending());
            }
        }
    }

    bool WalkTo(Transform player, Transform target)
    {
        Vector3 pos = player.position;

        pos.x = Mathf.MoveTowards(
            pos.x,
            target.position.x,
            speed * Time.deltaTime);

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

    IEnumerator Ending()
    {
        yield return new WaitUntil(() => Ready(anim1) && Ready(anim2));
        yield return new WaitForSeconds(endDelay);

        Debug.Log("111");
        textParent.gameObject.SetActive(false);
        cam.enabled = false;
        cam.transform.position = cameraEndPoint.position;
    }

    IEnumerator ShowTexts()
    {
        while (true)
        {
            TextMeshProUGUI newText = Instantiate(textPrefab, textParent);

            newText.text = "前程似锦!!";

            newText.fontSize = Random.Range(minSize, maxSize);

            // 固定屏幕位置
            RectTransform canvasRect = textParent;

            float x = Random.Range(
                -canvasRect.rect.width / 2,
                canvasRect.rect.width / 2
            );

            float y = Random.Range(
                -canvasRect.rect.height / 2,
                canvasRect.rect.height / 2
            );

            newText.rectTransform.anchoredPosition = new Vector2(x, y);


            yield return new WaitForSeconds(textInterval);
        }
    }

}



