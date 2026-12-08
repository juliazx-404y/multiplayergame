using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void LateUpdate()
    {
        Vector3 middle = (player1.position + player2.position) / 2f;
        if(middle.y<-8f)
        {
            middle.y = middle.y + 2f;
        }
        else
        {
            middle.y = middle.y + 4.5f;
        }
        if (middle.x < minX)
            middle.x = minX;
        if (middle.x > maxX)
            middle.x = maxX;
        if (middle.y < minY)
            middle.y = minY;
        if (middle.y > maxY)
            middle.y = maxY;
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
