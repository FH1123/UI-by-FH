using UnityEngine;
using UnityEngine.UI;

public class ButtonClickEffect : MonoBehaviour
{
    public GameObject targetImage; // 需要显示/隐藏的 Image 对象
    private bool isVisible = false; // 标记当前是否显示

    private void Start()
    {
        targetImage.SetActive(false); // 默认隐藏目标 Image
    }

    public void OnButtonClick()
    {
        isVisible = !isVisible; // 切换显示状态
        targetImage.SetActive(isVisible);
    }
}
