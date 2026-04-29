using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject inGameUI;
    public GameObject loadingUI;
    public GameObject propUI;
    public GameObject audioUI;
    public GameObject exitUI;
    public GameObject gameOverUI;
    public CinemachineImpulseSource impulseSource;

    [HideInInspector] public string inGameUiStr= "inGameUI";
    [HideInInspector] public string loadingUiStr="loadingUI";
    [HideInInspector] public string propUiStr="propUI";
    [HideInInspector] public string audioUiStr="audioUI";
    [HideInInspector] public string exitUiStr="exitUI";
    [HideInInspector] public string gameOverStr="gameOverUI";



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void Start()
    {
        InitUI();
    }

    public void PauseGame(bool canPause)
    {
        if (canPause == true)
        {
            Time.timeScale = 0f;
        }
        else if (canPause == false)
        {
            Time.timeScale = 1f;
        }
    }


    public void SwitchUI(string uiName)
    {
        inGameUI.SetActive(false);
        loadingUI.SetActive(false);
        propUI.SetActive(false);
        audioUI.SetActive(false);
        exitUI.SetActive(false);
        gameOverUI.SetActive(false);

        switch (uiName){
            case "inGameUI":
                PauseGame(false);
                inGameUI.SetActive(true); 
                PlayerController.Instance.playerInput.SwitchCurrentActionMap("Act");
                break;
            case "loadingUI":
                PlayerController.Instance.playerInput.SwitchCurrentActionMap("UI");
                PauseGame(true);
                loadingUI.SetActive(true);
                break;
            case "propUI":
                PlayerController.Instance.playerInput.SwitchCurrentActionMap("UI");
                PauseGame(true);
                propUI.SetActive(true);
                break;
            case "audioUI":
                PlayerController.Instance.playerInput.SwitchCurrentActionMap("UI");
                PauseGame(true);
                audioUI.SetActive(true);
                break;
            case "exitUI":
                PlayerController.Instance.playerInput.SwitchCurrentActionMap("UI");
                PauseGame(true);
                exitUI.SetActive(true);
                break;
            case "gameOverUI":
                PlayerController.Instance.playerInput.SwitchCurrentActionMap("UI");
                PauseGame(true);
                gameOverUI.SetActive(true);
                break;
        }
        AudioManager.instance.PlayAudioClip(AudioManager.instance.ui_click);
    }


    public void InitUI()
    {
        SwitchUI("inGameUI");
    }

    public void TriggerImpulseSource(float force =1f)
    {
        if (impulseSource!=null)
        {
            impulseSource.GenerateImpulse(force);
            Debug.Log("Camera shake triggered with force: " + force);
        }
    }

    public void SwitchAudioUI()
    {
        SwitchUI(audioUiStr);
    }

    public void SwitchInGameUI()
    {
        SwitchUI(inGameUiStr);
    }

    public void SwitchExitUI()
    {
        SwitchUI(exitUiStr);
    }

    public void SwitchWelcomScene()
    {
        SceneManager.LoadScene("Welcome");
        ResManager.Instance.ReleaseAll();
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
