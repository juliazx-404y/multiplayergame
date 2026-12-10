using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class deathzone3 : MonoBehaviour
{
    public BoxCollider2D body1;
    public BoxCollider2D body2;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("12243532");
            body1.attachedRigidbody.position = new Vector2(-43.1f, 8.6f);
            body2.attachedRigidbody.position = new Vector2(-42.1f, 8.6f);
        }
    }
}