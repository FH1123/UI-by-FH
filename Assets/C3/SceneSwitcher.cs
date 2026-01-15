using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSwitcher : MonoBehaviour
{
    public Button yourButton; // 在 Unity 编辑器中分配你的按钮
    public string sceneName;  // 指定要跳转的场景名称

    void Start()
    {
        if (yourButton != null)
        {
            yourButton.onClick.AddListener(ChangeScene);
        }
    }

    void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
