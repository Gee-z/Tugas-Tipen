using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LoseScreenUIHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text enemyBeatenText;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private GameObject loseScreenUI;
    void Start()
    {
        GameManager.instance.onPlayerDeath.AddListener(OpenLoseScreenUI);
        loseScreenUI.SetActive(false);
    }
    void OpenLoseScreenUI()
    {
        loseScreenUI.SetActive(true);
        scoreText.text = "Score : " + ScoreManager.instance.score.ToString();
        enemyBeatenText.text = "Enemies Beaten : " + (ScoreManager.instance.score / ScoreManager.instance.scoreAdd ).ToString();
        roundText.text = "Round Reached : " + GameManager.instance.currentRound.ToString();
    }
    public void RestartGame()
    {
        SceneChanger.instance.ChangeScene("GameScene");
    }
    public void MainMenu()
    {
        SceneChanger.instance.ChangeScene("MenuScene");
    }
}
