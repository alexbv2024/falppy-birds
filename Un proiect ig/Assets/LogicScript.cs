using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int score;
    public Text scoreTxt;
    public GameObject gameoverscreen;
    
    
    [ContextMenu("Add score")]
    
    public void addScore()
    {
        score+=1;
        scoreTxt.text=score.ToString();
    }
    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void gameOver()
    {
        gameoverscreen.SetActive(true);
        
    }
}
