using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ClickEffect : MonoBehaviour, IPointerClickHandler
{
    public GameObject targetImage; // 目标 Image 对象（包括子物体）
    private bool isVisible = false; // 标记当前是否显示

    private void Start()
    {
        targetImage.SetActive(false); // 默认隐藏
        Debug.Log("初始化：目标对象已隐藏");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isVisible = !isVisible; // 切换显示状态
        targetImage.SetActive(isVisible);
        Debug.Log("点击事件触发，目标对象状态：" + isVisible);
    }
}
