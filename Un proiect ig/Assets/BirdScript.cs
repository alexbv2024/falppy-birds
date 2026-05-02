using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D RG;
    public LogicScript logic;
    public float flap=10;
    public bool birdalive=true;
    void Start()
    {
        
        logic=GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)&&birdalive)
        {
            RG.linearVelocity=Vector2.up*10;
        }
        
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdalive=false;
    }
}