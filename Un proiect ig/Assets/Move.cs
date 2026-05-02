using UnityEngine;

public class Move : MonoBehaviour
{
    public float moveSpeed=7;
    public float deadZone=-50;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position+=Vector3.left*moveSpeed*Time.deltaTime;
        if (transform.position.x < deadZone)
        {
            Debug.Log("no pipe");
            Destroy(gameObject);
        }
    }
}
