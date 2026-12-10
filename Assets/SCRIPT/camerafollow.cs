using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;
    public float floorY = -10.95f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void LateUpdate()

    {
        Vector3 middle = (player1.position + player2.position) / 2f;
        //first floor
        floorY = -10.95f;
       
        if (player1.position.y > 5.3f && player2.position.y > 5.3f)
        {
            floorY = 10.72f;
        }
        if (player1.position.y > 16f && player2.position.y > 16f)
        {
            floorY = 21.6f;
        }

        if (player1.position.y > -5.3f && player2.position.y > -5.3f && player1.position.y <5.3f && player2.position.y <5.3f)
        {
            floorY = 0f;
        }
       
        middle.y = middle.y + 2.5f;

       
        if (middle.x < minX)
            middle.x = minX;
        if (middle.x > maxX)
            middle.x = maxX;

        if (middle.y < floorY - 0.5f)
            middle.y = floorY - 0.5f;
        if (middle.y >floorY+0.5f)
            middle.y = floorY + 0.5f;
        if (middle.y < -10.95f)
            middle.y = -10.95f;
        transform.position = new Vector3(middle.x, middle.y, transform.position.z);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
