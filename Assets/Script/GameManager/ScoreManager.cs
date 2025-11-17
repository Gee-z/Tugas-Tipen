using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class ScoreManager : MonoBehaviour
{
    [SerializeField] public int scoreAdd = 2000;
    public int score { get; private set; }
    public static ScoreManager instance;
    
    private void Awake()
    {
        instance = this;
        score = 0;
    }
    public void AddScore()
    {
        score += scoreAdd;
    }
    public void saveScore()
    {
        if(score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", score);
        }
    }
}
