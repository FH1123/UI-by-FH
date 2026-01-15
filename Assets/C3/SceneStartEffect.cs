using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScenePulseEffect : MonoBehaviour
{
    [Header("🔴 红色脉冲设置")]
    public Image redPulseOverlay;         // 全屏红色 UI Image
    public float pulseDuration = 0.4f;    // 每次脉冲时长
    public float pulseAlpha = 0.25f;      // 红色脉冲的透明度强度

    [Header("📸 摄像机畸变设置")]
    public Camera mainCamera;
    public float zoomScale = 1.02f;       // 畸变基础缩放
    public float zoomJitter = 0.015f;     // 抖动缩放幅度

    [Header("📅 演出节奏设置")]
    public float pulseInterval = 1.5f;    // 脉冲间隔时间
    public float totalTime = 15f;         // 演出持续总时长（你刚说改成 15 秒）

    [Header("🖼️ 最终呈现图设置")]
    public GameObject finalImage;         // 最后出现的 UI Image
    public float finalFadeTime = 2f;      // 最终图淡入时间

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        // 初始隐藏最终图
        if (finalImage != null)
        {
            finalImage.SetActive(true);
            Image img = finalImage.GetComponent<Image>();
            if (img != null)
            {
                Color c = img.color;
                c.a = 0f;
                img.color = c;
                finalImage.SetActive(false);
            }
        }

        StartCoroutine(PulseLoop());
    }

    IEnumerator PulseLoop()
    {
        float time = 0f;
        while (time < totalTime)
        {
            StartCoroutine(DoPulse());
            yield return new WaitForSeconds(pulseInterval);
            time += pulseInterval;
        }

        StartCoroutine(ShowFinalImage());
    }

    IEnumerator DoPulse()
    {
        float t = 0f;
        Color baseColor = redPulseOverlay.color;
        Vector3 originalScale = mainCamera.transform.localScale;

        while (t < 1f)
        {
            t += Time.deltaTime / pulseDuration;
            float curve = Mathf.Sin(t * Mathf.PI);

            // 红色叠加
            redPulseOverlay.color = new Color(baseColor.r, baseColor.g, baseColor.b, curve * pulseAlpha);

            // 摄像机视觉畸变
            mainCamera.transform.localScale = Vector3.one * (zoomScale + curve * zoomJitter);

            yield return null;
        }

        redPulseOverlay.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
        mainCamera.transform.localScale = Vector3.one;
    }

    IEnumerator ShowFinalImage()
    {
        finalImage.SetActive(true);
        Image img = finalImage.GetComponent<Image>();
        Color c = img.color;
        c.a = 0f;
        img.color = c;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / finalFadeTime;
            c.a = Mathf.SmoothStep(0f, 1f, t);
            img.color = c;
            yield return null;
        }
    }
}
