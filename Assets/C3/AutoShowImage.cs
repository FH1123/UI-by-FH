using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AutoShowImage : MonoBehaviour
{
    public GameObject targetImage;   // 目标 Image 对象
    public CanvasGroup canvasGroup;  // 控制淡入透明度
    public float delayTime = 1f;     // 延迟时间（1秒后开始淡入）
    public float fadeDuration = 2f;  // 渐变时间（2秒内缓慢显示）
    public float startScale = 0.5f;  // 初始缩放（50%）
    public float endScale = 1f;      // 最终缩放（100%）

    private void Start()
    {
        targetImage.SetActive(false); // 初始隐藏
        StartCoroutine(FadeInImage()); // 启动动画
    }

    private IEnumerator FadeInImage()
    {
        yield return new WaitForSeconds(delayTime); // 等待 1 秒

        targetImage.SetActive(true); // 激活对象
        canvasGroup.alpha = 0f; // 初始透明度
        targetImage.transform.localScale = Vector3.one * startScale; // 初始缩放

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / fadeDuration;

            // 透明度渐变
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, progress);
            // 缩放渐变
            targetImage.transform.localScale = Vector3.Lerp(Vector3.one * startScale, Vector3.one * endScale, progress);

            yield return null;
        }

        // 最终状态
        canvasGroup.alpha = 1f;
        targetImage.transform.localScale = Vector3.one * endScale;
    }
}
