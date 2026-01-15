using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public CanvasGroup fadeCanvasGroup; // UI遮罩
    public float fadeDuration = 1f; // 过渡时间

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }

    private IEnumerator FadeIn()
    {
        fadeCanvasGroup.alpha = 1;
        fadeCanvasGroup.blocksRaycasts = true; // 开始时阻挡点击

        while (fadeCanvasGroup.alpha > 0)
        {
            fadeCanvasGroup.alpha -= Time.deltaTime / fadeDuration;
            yield return null;
        }

        fadeCanvasGroup.blocksRaycasts = false; // 透明后允许点击
    }

    private IEnumerator FadeOut(string sceneName)
    {
        fadeCanvasGroup.alpha = 0;
        fadeCanvasGroup.blocksRaycasts = false; // 允许点击按钮

        while (fadeCanvasGroup.alpha < 1)
        {
            fadeCanvasGroup.alpha += Time.deltaTime / fadeDuration;
            yield return null;
        }

        fadeCanvasGroup.blocksRaycasts = true; // 过渡过程中阻止点击
        SceneManager.LoadScene(sceneName);
    }
}
