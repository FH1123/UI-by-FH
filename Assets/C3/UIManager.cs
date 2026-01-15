using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public InputField inputField;  // 关联输入框
    public GameObject popupWindow; // 关联悬浮窗
    public string sceneName;       // 在 Unity 编辑器里设置场景名称

    public void ClearText()
    {
        inputField.text = "";
    }

    public void ShowPopup()
    {
        popupWindow.SetActive(true);
    }

    public void ClosePopup()
    {
        Debug.Log("ClosePopup 被调用");
        popupWindow.SetActive(false);
    }

        public void ChangeScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName); // 运行时跳转到 Unity 编辑器设定的场景
        }
        else
        {
            Debug.LogWarning("场景名称未设置，请在 Inspector 面板中设置 sceneName！");
        }
    }
}
