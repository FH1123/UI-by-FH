using UnityEngine;
using UnityEngine.UI;

public class TextSlideIn : MonoBehaviour
{
    public Text textObject;
    public float transitionTime = 0.8f;
    public float startOffsetX = -300f; // 让文本从更左侧进入
    public float endOffsetX = -100f; // 最终位置向左偏移

    private CanvasGroup canvasGroup;
    private RectTransform textTransform;

    private void Awake()
    {
        if (textObject != null)
        {
            textTransform = textObject.GetComponent<RectTransform>();
            canvasGroup = textObject.GetComponent<CanvasGroup>();

            if (canvasGroup == null)
                canvasGroup = textObject.gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void OnEnable()
    {
        AnimateText();
    }

    public void AnimateText()
    {
        if (textObject != null && textTransform != null && canvasGroup != null)
        {
            // 让文本从左侧偏移处开始
            textTransform.anchoredPosition = new Vector2(startOffsetX, textTransform.anchoredPosition.y);
            canvasGroup.alpha = 0;

            // 移动到更靠左的位置
            LeanTween.value(textObject.gameObject, startOffsetX, endOffsetX, transitionTime)
                .setEase(LeanTweenType.easeOutQuad)
                .setOnUpdate((float value) =>
                {
                    textTransform.anchoredPosition = new Vector2(value, textTransform.anchoredPosition.y);
                });

            // 渐显
            LeanTween.value(textObject.gameObject, 0, 1, transitionTime).setOnUpdate((float alphaValue) =>
            {
                canvasGroup.alpha = alphaValue;
            });
        }
    }
}
