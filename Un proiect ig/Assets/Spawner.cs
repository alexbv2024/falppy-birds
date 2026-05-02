using System.Threading;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject pipe;
    
    public float spawnRate = 4;
    private float time = 0;
    public float heightOf=2;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (time < spawnRate)
        {
            time += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            time=0;
        }
    }
    void spawnPipe()
    {
        float lowestpoint=transform.position.y-heightOf;
        float highestpoint=transform.position.y+heightOf;
        Instantiate(pipe, new Vector3(transform.position.x,Random.Range(lowestpoint,highestpoint),0), transform.rotation);
    }
}
