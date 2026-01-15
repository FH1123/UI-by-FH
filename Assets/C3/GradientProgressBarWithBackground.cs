using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement; // 需要加载场景

public class GradientProgressBarWithBlackTransition : MonoBehaviour
{
    public Slider progressBar;  // 进度条
    public Text mainText;       // 主文本
    public Text offsetText;     // 偏移文本（重叠错位）
    public Image backgroundImage1; // 初始背景图片
    public Image backgroundImage2; // 切换后的背景图片（初始隐藏）
    public Image blackOverlay;  // 黑色幕布（用于过渡）
    public float transitionSpeed = 1.5f; // 黑色幕布渐变时间
    public float loadingTime = 5f; // 加载时间
    public string sceneName = "NextScene"; // 目标场景名

    private float elapsedTime = 0f;
    private bool hasTriggeredTransition = false;
    private bool hasTriggeredSceneSwitch = false;

    private Gradient mainGradient;
    private Gradient offsetGradient;

    void Start()
    {
        blackOverlay.color = new Color(0f, 0f, 0f, 0f); // 黑色 + 完全透明
        backgroundImage2.gameObject.SetActive(false); // 初始隐藏新背景

        mainGradient = new Gradient();
        mainGradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.red, 0.0f),
                new GradientColorKey(Color.yellow, 0.33f),
                new GradientColorKey(Color.green, 0.66f),
                new GradientColorKey(Color.blue, 1.0f)
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(1.0f, 1.0f) }
        );

        offsetGradient = new Gradient();
        offsetGradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.blue, 0.0f),
                new GradientColorKey(Color.magenta, 0.33f),
                new GradientColorKey(Color.cyan, 0.66f),
                new GradientColorKey(Color.white, 1.0f)
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(1.0f, 1.0f) }
        );
    }

    void Update()
    {
        if (elapsedTime < loadingTime)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / loadingTime);

            progressBar.value = progress;

            mainText.text = $"加载中 {Mathf.RoundToInt(progress * 100)}%";
            offsetText.text = mainText.text;

            mainText.color = mainGradient.Evaluate(progress);
            offsetText.color = offsetGradient.Evaluate(progress);

            if (progress >= 0.65f && !hasTriggeredTransition)
            {
                hasTriggeredTransition = true;
                StartCoroutine(TransitionWithBlackOverlay());
            }
        }

        // 当进度条达到 100% 时，等待 2 秒后跳转场景
        if (progressBar.value >= 1.0f && !hasTriggeredSceneSwitch)
        {
            hasTriggeredSceneSwitch = true;
            StartCoroutine(SwitchSceneAfterDelay());
        }
    }

    IEnumerator TransitionWithBlackOverlay()
    {
        float duration = transitionSpeed;
        float elapsedTime = 0f;

        while (elapsedTime < duration / 2)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / (duration / 2);

            blackOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(0f, 1f, t));
            yield return null;
        }

        backgroundImage1.gameObject.SetActive(false);
        backgroundImage2.gameObject.SetActive(true);

        elapsedTime = 0f;

        while (elapsedTime < duration / 2)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / (duration / 2);

            blackOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(1f, 0f, t));
            yield return null;
        }
    }

    IEnumerator SwitchSceneAfterDelay()
    {
        yield return new WaitForSeconds(3.5f); // 等待 2 秒
        SceneManager.LoadScene(sceneName); // 跳转到指定场景
    }
}
