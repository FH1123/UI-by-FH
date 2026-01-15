using UnityEngine;
using UnityEngine.UI;

public class ButtonSlideIn : MonoBehaviour
{
    public Button buttonObject;
    public float transitionTime = 0.8f;
    public float startOffsetX = -300f; // 初始位置偏左
    public float endOffsetX = 100f; // 最终偏移位置

    private CanvasGroup canvasGroup;
    private RectTransform buttonTransform;

    private void Awake()
    {
        if (buttonObject != null)
        {
            buttonTransform = buttonObject.GetComponent<RectTransform>();
            canvasGroup = buttonObject.GetComponent<CanvasGroup>();

            if (canvasGroup == null)
                canvasGroup = buttonObject.gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void OnEnable()
    {
        AnimateButton();
    }

    public void AnimateButton()
    {
        if (buttonObject != null && buttonTransform != null && canvasGroup != null)
        {
            // 让按钮从左侧偏移处开始
            buttonTransform.anchoredPosition = new Vector2(startOffsetX, buttonTransform.anchoredPosition.y);
            canvasGroup.alpha = 0;

            // 位置动画：使用 LeanTween.value 直接控制 anchoredPosition.x
            LeanTween.value(buttonObject.gameObject, startOffsetX, endOffsetX, transitionTime)
                .setEase(LeanTweenType.easeOutQuad)
                .setOnUpdate((float value) =>
                {
                    buttonTransform.anchoredPosition = new Vector2(value, buttonTransform.anchoredPosition.y);
                });

            // 渐显动画
            LeanTween.value(buttonObject.gameObject, 0, 1, transitionTime).setOnUpdate((float alphaValue) =>
            {
                canvasGroup.alpha = alphaValue;
            });
        }
    }
}
