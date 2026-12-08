using UnityEngine;

public class teleport : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter2D(Collider2D other)
    {
        other.transform.position = new Vector3(-42.9f, -4f, 0f);

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}