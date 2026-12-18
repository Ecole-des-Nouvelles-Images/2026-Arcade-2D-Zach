using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("Level")]
    public String SceneToLoad;
    
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject darkPausePanel;
    public GameObject leaveGamePanel;
    public GameObject settingsPanel;
    public GameObject displaySettingsPanel;
    public GameObject inputSettingsPanel;
    public GameObject audioAndLanguageSettingsPanel;
    
    [Header("Pause Buttons")]
    public Button resumeButton;
    public Button settingsButton;
    public Button quitButton;
    
    [Header("Confirm Leave Game Buttons")]
    public Button confirmLeaveGameButton;
    public Button cancelLeaveGameButton;
    
    [Header("Settings Buttons")]
    public Button openDisplayButton;
    public Button openInputButton;
    public Button openAudioAndLanguageButton;
    public Button closeSettingsButton;
    
    [Header("Display Settings Buttons")]
    public Toggle toggleFullscreen;
    public TMPro.TMP_Dropdown resolutionDropdown;
    public Button returnDisplayButton;
    
    [Header("Input Settings Buttons")]
    public Button returnInputButton;
    
    [Header("Audio And Language Settings")]
    public Slider soundsSlider;
    public Slider musicSlider;
    public TMPro.TMP_Dropdown languageDropdown;
    public Button returnAudioAndLanguageButton;

    public static PauseMenuController instance;
    private bool _isPaused;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        resumeButton.onClick.AddListener(ClosePause);
        settingsButton.onClick.AddListener(OpenSettings);
        
        quitButton.onClick.AddListener(OpenLeaveGame);
        confirmLeaveGameButton.onClick.AddListener(QuitGame);
        cancelLeaveGameButton.onClick.AddListener(CancelLeaveGame);
        
        openDisplayButton.onClick.AddListener(OpenDisplay);
        openInputButton.onClick.AddListener(OpenInput);
        openAudioAndLanguageButton.onClick.AddListener(OpenAudioAndLanguage);
        closeSettingsButton.onClick.AddListener(CloseSettings);
        
        toggleFullscreen.onValueChanged.AddListener(SetFullscreen);
        returnDisplayButton.onClick.AddListener(CloseDisplay);
        
        returnInputButton.onClick.AddListener(CloseInput);
        
        returnAudioAndLanguageButton.onClick.AddListener(CloseAudioAndLanguage);
    }

    //Open🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀
    public void OpenPause()
    {
        if (GameManager.instance.gameMangerState != GameManager.GameState.Playing) return;
        GameManager.instance.ChangeState(GameManager.GameState.Paused);
        pausePanel.SetActive(true);
        darkPausePanel.SetActive(true);
        Time.timeScale = 0f;
        _isPaused = true;
    }

    private void OpenLeaveGame()
    {
        pausePanel.SetActive(false);
        leaveGamePanel.SetActive(true);
    }
    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    private void OpenDisplay()
    {
        displaySettingsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    private void OpenInput()
    {
        inputSettingsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    private void OpenAudioAndLanguage()
    {
        audioAndLanguageSettingsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }
    
    //Close🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀🚀
    public void ClosePause()
    {
        GameManager.instance.ChangeState(GameManager.GameState.Playing);
        pausePanel.SetActive(false);
        darkPausePanel.SetActive(false);
        Time.timeScale = 1f;
        _isPaused = false;
    }

    private void CancelLeaveGame()
    {
        leaveGamePanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    private void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneToLoad);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    private void CloseDisplay()
    {
        displaySettingsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void CloseInput()
    {
        inputSettingsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void CloseAudioAndLanguage()
    {
        audioAndLanguageSettingsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void AttemptPause()
    {
        if (!_isPaused)
        {
            OpenPause();
        }
        else if(_isPaused)
        {
            if (pausePanel.activeInHierarchy){
                ClosePause();}
            if (settingsPanel.activeInHierarchy){
                CloseSettings();}

            if (displaySettingsPanel.activeInHierarchy){
                CloseDisplay();}

            if (inputSettingsPanel.activeInHierarchy){
                CloseInput();}
            if (audioAndLanguageSettingsPanel.activeInHierarchy){
                CloseAudioAndLanguage();}
        }
    }
    
    //Other Actions
    private void SetFullscreen(bool isFullscreen) => Screen.fullScreen = isFullscreen;
}
