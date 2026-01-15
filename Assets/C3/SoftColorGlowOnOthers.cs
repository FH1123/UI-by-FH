using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class ProgressiveGlowOnOthers : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text[] targetTexts;
    public Color glowColor = new Color(1f, 0.8f, 0.2f); // 发光偏黄
    public float duration = 0.6f;
    public float glowScale = 1.15f;

    private Color[] originalColors;
    private Vector3[] originalScales;

    void Start()
    {
        originalColors = new Color[targetTexts.Length];
        originalScales = new Vector3[targetTexts.Length];

        for (int i = 0; i < targetTexts.Length; i++)
        {
            originalColors[i] = targetTexts[i].color;
            originalScales[i] = targetTexts[i].rectTransform.localScale;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        for (int i = 0; i < targetTexts.Length; i++)
        {
            StopCoroutine("GlowRoutine_" + i);
            StartCoroutine(GlowRoutine(targetTexts[i], originalColors[i], glowColor, originalScales[i], originalScales[i] * glowScale, "GlowRoutine_" + i));
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        for (int i = 0; i < targetTexts.Length; i++)
        {
            StopCoroutine("GlowRoutine_" + i);
            StartCoroutine(GlowRoutine(targetTexts[i], targetTexts[i].color, originalColors[i], targetTexts[i].rectTransform.localScale, originalScales[i], "GlowRoutine_" + i));
        }
    }

    IEnumerator GlowRoutine(Text text, Color fromColor, Color toColor, Vector3 fromScale, Vector3 toScale, string routineName)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float eased = Mathf.SmoothStep(0f, 1f, t);

            // 颜色逐渐变化，从原色 → 发光色
            text.color = Color.Lerp(fromColor, toColor, eased);

            // 同时缩放模拟外扩视觉
            text.rectTransform.localScale = Vector3.Lerp(fromScale, toScale, eased);

            yield return null;
        }
    }
}
