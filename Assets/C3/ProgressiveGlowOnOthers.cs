using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class SoftColorGlowOnOthers : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text[] otherTexts;
    public Color glowColor = new Color(1f, 0.8f, 0.3f); // 柔和发光色
    public float fadeTime = 0.4f;

    private Color[] originalColors;
    private Coroutine[] fadeCoroutines;

    void Start()
    {
        originalColors = new Color[otherTexts.Length];
        fadeCoroutines = new Coroutine[otherTexts.Length];

        for (int i = 0; i < otherTexts.Length; i++)
        {
            originalColors[i] = otherTexts[i].color;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        for (int i = 0; i < otherTexts.Length; i++)
        {
            if (fadeCoroutines[i] != null)
                StopCoroutine(fadeCoroutines[i]);

            fadeCoroutines[i] = StartCoroutine(FadeColor(otherTexts[i], otherTexts[i].color, glowColor, i));
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        for (int i = 0; i < otherTexts.Length; i++)
        {
            if (fadeCoroutines[i] != null)
                StopCoroutine(fadeCoroutines[i]);

            fadeCoroutines[i] = StartCoroutine(FadeColor(otherTexts[i], otherTexts[i].color, originalColors[i], i));
        }
    }

    IEnumerator FadeColor(Text txt, Color from, Color to, int index)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeTime;
            txt.color = Color.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        fadeCoroutines[index] = null;
    }
}
