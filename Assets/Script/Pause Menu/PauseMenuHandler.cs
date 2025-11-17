using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenuHandler : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(pauseMenuUI.activeSelf)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
    }
    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        SceneChanger.instance.ChangeScene("GameScene");
        Time.timeScale = 1f;
    }
    public void MainMenu()
    {
        SceneChanger.instance.ChangeScene("MenuScene");
        Time.timeScale = 1f;
    }
    public void OpenSettings()
    {
        AudioSettingManager.instance.OpenSettingUI();
    }

}
