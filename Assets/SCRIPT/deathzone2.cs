using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class deathzone2 : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
            body1.attachedRigidbody.position = new Vector2(-42.9f, -4f);
            body2.attachedRigidbody.position = new Vector2(-42.9f, -4f);
        }
    }
}
