using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    int score;
    public static GameManager inst;
    public TMP_Text scoreText;
    [SerializeField] PlayerMovement playerMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inst = this; //singleton

        
    }

    public void IncrementScore() {
        score++;
        scoreText.text = "Score: " + score;
        playerMovement.speed += playerMovement.speedIncreasePerPoint;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
