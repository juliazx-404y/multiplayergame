using UnityEngine;

public class teleport1 : MonoBehaviour
{
    public camerafollow cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter2D(Collider2D other)
    {
        other.transform.position = new Vector3(-43.1f, 8.6f, 0f);
        cam.floorY = 10.72f;
    }

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    
}