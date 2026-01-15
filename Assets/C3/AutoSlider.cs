using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // 引入场景管理

public class AutoSlider : MonoBehaviour
{
    public Slider progressSlider;  // 进度条
    public Image fillImage;        // 加载进度图
    public GameObject backgroundObject;  // 旧背景对象（包含所有子集）
    public GameObject nextObject;  // 新背景对象（包含所有子集）
    public Image fadeOverlay;      // 黑色遮罩层
    public float fillSpeed = 0.05f; // 进度增加速度（变慢）
    public float fadeDuration = 1.5f; // 过渡时间（黑色淡入淡出）
    public float transitionDelay = 2f; // 场景跳转延迟时间
    public string targetSceneName = "NextScene"; // 目标场景名称
    private float targetProgress = 0;
    private bool hasTransitioned = false; // 标记是否已完成切换

    private void Start()
    {
        targetProgress = progressSlider.value;
        backgroundObject.SetActive(true);
        nextObject.SetActive(false); // 初始隐藏新图片及其所有子对象
        fadeOverlay.gameObject.SetActive(false); // 初始隐藏遮罩层
    }

    private void Update()
    {
        // 逐渐增加滑条进度（速度更慢）
        if (progressSlider.value < 1)
        {
            targetProgress += fillSpeed * Time.deltaTime;
            progressSlider.value = Mathf.Clamp(targetProgress, 0, 1);
        }

        // 在90%进度时启动黑色遮罩层过渡（仅执行一次）
        if (progressSlider.value >= 0.9f && !hasTransitioned)
        {
            hasTransitioned = true; // 只执行一次
            StartCoroutine(FadeToBlack());
        }

        // 进度条达到 100% 后触发场景跳转
        if (progressSlider.value >= 1f)
        {
            StartCoroutine(TransitionToScene());
        }
    }

    private IEnumerator FadeToBlack()
    {
        fadeOverlay.gameObject.SetActive(true);
        fadeOverlay.canvasRenderer.SetAlpha(0f);

        // 黑色淡入
        fadeOverlay.CrossFadeAlpha(1f, fadeDuration, false);
        yield return new WaitForSeconds(fadeDuration);

        // **隐藏旧背景整个对象**
        backgroundObject.SetActive(false);

        // **显示新背景整个对象**
        nextObject.SetActive(true);

        // 黑色淡出
        fadeOverlay.CrossFadeAlpha(0f, fadeDuration, false);
        yield return new WaitForSeconds(fadeDuration);

        fadeOverlay.gameObject.SetActive(false); // 隐藏遮罩层
    }

    private IEnumerator TransitionToScene()
    {
        yield return new WaitForSeconds(transitionDelay); // 等待 2 秒

        fadeOverlay.gameObject.SetActive(true); // 显示黑色遮罩层进行过渡
        fadeOverlay.CrossFadeAlpha(1f, fadeDuration, false); // 黑色渐变出现
        yield return new WaitForSeconds(fadeDuration); // 等待淡入完成

        SceneManager.LoadScene(targetSceneName); // 跳转到目标场景
    }
}
