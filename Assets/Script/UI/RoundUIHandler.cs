using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class RoundUIHandler : MonoBehaviour
{
    public TMP_Text roundText;
    public TMP_Text scoreText;
    void Start()
    {
        GameManager.instance.onAttackComplete.AddListener(UpdateRoundUI);
        GameManager.instance.onBattleStart.AddListener(UpdateScoreUI);
        UpdateRoundUI();
        UpdateScoreUI();
    }
    public void UpdateRoundUI()
    {
        roundText.text = GameManager.instance.currentRound.ToString();
    }
    public void UpdateScoreUI()
    {
        scoreText.text = "Score : " + ScoreManager.instance.score.ToString();
    } 
}
