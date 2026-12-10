using UnityEngine;

public class fall : MonoBehaviour
{
    public Rigidbody2D fan;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name == "player1"||other.name =="player2"&&!other.isTrigger)
        {
            fan.gravityScale = 1f;
        }
    }
}
