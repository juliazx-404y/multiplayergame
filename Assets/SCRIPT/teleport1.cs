using UnityEngine;

public class teleport1 : MonoBehaviour
{
    public camerafollow cam;
    public BoxCollider2D body1;
    public BoxCollider2D body2;

    bool inside1 = false;
    bool inside2 = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == body1)
            inside1 = true;

        if (other == body2)
            inside2 = true;

        if (inside1 && inside2)
        {
            body1.attachedRigidbody.position = new Vector2(-43.1f, 8.6f);
            body2.attachedRigidbody.position = new Vector2(-42.1f, 8.6f);

            cam.floorY = 10.72f;

            inside1 = false;
            inside2 = false;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == body1)
            inside1 = false;

        if (other == body2)
            inside2 = false;
    }
}