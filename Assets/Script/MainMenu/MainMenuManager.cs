using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class MainMenuManager : MonoBehaviour
{
    public TMP_Text highScoreText;
    void Start()
    {
        highScoreText.text = "High Score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
    }
    public void StartGame()
    {
        SceneChanger.instance.ChangeScene("GameScene");
    }
    public void OpenSettings()
    {
        AudioSettingManager.instance.OpenSettingUI();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
