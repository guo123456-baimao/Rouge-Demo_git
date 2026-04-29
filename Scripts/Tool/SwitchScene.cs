using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchScene : MonoBehaviour
{
    public void SwitchWelcomScene()
    {
        SceneManager.LoadScene("Welcom");
    }

    public void SwitchGameScene()
    {
        SceneManager.LoadScene("Game");
    }

    public void ExitGame()
    {
    #if UNITY_EDITOR
            // 编辑器内停止运行
            UnityEditor.EditorApplication.isPlaying = false;
    #else
            // 打包后退出程序
            Application.Quit();
    #endif
    }

}
