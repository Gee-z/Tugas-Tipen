using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingManager : MonoBehaviour
{
    public AudioMixer mixer;

    public Slider masterSlider;
    public Slider sfxSlider;
    public Slider bgmSlider;
    public GameObject settingUI;

    public float masterVolume { get; private set; }
    public float sfxVolume { get; private set; }
    public float bgmVolume { get; private set; }
    public static AudioSettingManager instance;
    public void OpenSettingUI()
    {
        settingUI.SetActive(true);
    }
    public void CloseSettingUI()
    {
        settingUI.SetActive(false);
    }
    private void Awake()
    {
        instance = this;

        masterVolume = PlayerPrefs.GetFloat("masterVol", 1f);
        sfxVolume = PlayerPrefs.GetFloat("sfxVol", 1f);
        bgmVolume = PlayerPrefs.GetFloat("bgmVol", 1f);

        masterSlider.value = masterVolume;
        sfxSlider.value = sfxVolume;
        bgmSlider.value = bgmVolume;

        mixer.SetFloat("Master", Mathf.Log10(masterVolume) * 20f);
        mixer.SetFloat("SFX", Mathf.Log10(sfxVolume) * 20f);
        mixer.SetFloat("BGM", Mathf.Log10(bgmVolume) * 20f);
    }

    public void ChangeMasterVolume()
    {
        masterVolume = masterSlider.value;
        PlayerPrefs.SetFloat("masterVol", masterVolume);
        mixer.SetFloat("Master", Mathf.Log10(masterVolume) * 20f);
    }

    public void ChangeSfxVolume()
    {
        sfxVolume = sfxSlider.value;
        PlayerPrefs.SetFloat("sfxVol", sfxVolume);
        mixer.SetFloat("SFX", Mathf.Log10(sfxVolume) * 20f);
    }

    public void ChangeBgmVolume()
    {
        bgmVolume = bgmSlider.value;
        PlayerPrefs.SetFloat("bgmVol", bgmVolume);
        mixer.SetFloat("BGM", Mathf.Log10(bgmVolume) * 20f);
    }
}
