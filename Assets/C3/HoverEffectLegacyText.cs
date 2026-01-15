using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class SmoothHoverAndClickEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Text targetText;
    public Color hoverColor = Color.cyan;
    public Color clickColor = Color.yellow;
    public float targetScale = 1.2f;
    public float clickScale = 1.35f;
    public float transitionDuration = 0.3f;

    private Color originalColor;
    private Vector3 originalScale;
    private Coroutine animationCoroutine;

    void Start()
    {
        if (targetText == null)
            targetText = GetComponent<Text>();

        originalColor = targetText.color;
        originalScale = targetText.rectTransform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StartEffect(hoverColor, originalScale * targetScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartEffect(originalColor, originalScale);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        StartEffect(clickColor, originalScale * clickScale);
    }

    void StartEffect(Color endColor, Vector3 endScale)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(AnimateEffect(endColor, endScale));
    }

    IEnumerator AnimateEffect(Color endColor, Vector3 endScale)
    {
        float t = 0f;
        Color startColor = targetText.color;
        Vector3 startScale = targetText.rectTransform.localScale;

        while (t < 1f)
        {
            t += Time.deltaTime / transitionDuration;
            float easedT = Mathf.SmoothStep(0f, 1f, t);
            targetText.color = Color.Lerp(startColor, endColor, easedT);
            targetText.rectTransform.localScale = Vector3.Lerp(startScale, endScale, easedT);
            yield return null;
        }

        targetText.color = endColor;
        targetText.rectTransform.localScale = endScale;
    }
}
