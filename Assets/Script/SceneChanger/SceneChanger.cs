using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    public Image blackScreen;
    public float fadeOutDuration = 0.5f;
    public float fadeInDuration = 0.5f;
    public float delayBeforeLoad = 0f;
    public static SceneChanger instance;

    private bool _isFading;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeScene(string sceneName)
    {
        if (_isFading) return;
        StartCoroutine(FadeAndChange(sceneName));
    }

    private IEnumerator FadeAndChange(string sceneName)
    {
        _isFading = true;

        Color c = blackScreen.color;
        float t = 0f;

        while(t < fadeOutDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(t / fadeOutDuration);
            blackScreen.color = c;
            yield return null;
        }

        if (delayBeforeLoad > 0f)
            yield return new WaitForSeconds(delayBeforeLoad);

        SceneManager.LoadScene(sceneName);

        t = fadeInDuration;
        while(t > 0f)
        {
            t -= Time.deltaTime;
            c.a = Mathf.Clamp01(t / fadeInDuration);
            blackScreen.color = c;
            yield return null;
        }

        _isFading = false;
    }
}
