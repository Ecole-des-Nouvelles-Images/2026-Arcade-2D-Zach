using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenuManager : MonoBehaviour
{
    [Header("Level")]
    public String SceneToLoad;
    
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public GameObject displaySettingsPanel;
    public GameObject inputSettingsPanel;
    public GameObject audioAndLanguageSettingsPanel;
    public GameObject characterSelectPanel;
   
    [Header("Main Panel Buttons")]
    public Button startButton;
    public Button openSettingsButton;
    public Button closeCharacterSelectButton;
    
    [Header("Main Settings Buttons")]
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
    
    
    [Header("Credits")]
    public Button openCreditsButton;
    public Button closeCreditsButton;
    public Button quitButton;
    


    public void Start()
    {
        startButton?.onClick.AddListener(OpenCharacterSelect);
        closeCharacterSelectButton?.onClick.AddListener(CloseCharacterSelect);
        
        openSettingsButton?.onClick.AddListener(OpenSettings);
        closeSettingsButton?.onClick.AddListener(CloseSettings);
        
        openCreditsButton?.onClick.AddListener(OpenCredits);
        closeCreditsButton?.onClick.AddListener(CloseCredits);
        
        openDisplayButton?.onClick.AddListener(OpenDisplay);
        returnDisplayButton?.onClick.AddListener(CloseDisplay);
        
        openInputButton?.onClick.AddListener(OpenInput);
        returnInputButton?.onClick.AddListener(CloseInput);
        
        openAudioAndLanguageButton?.onClick.AddListener(AudioAndLanguage);
        returnAudioAndLanguageButton?.onClick.AddListener(CloseAudioAndLanguage);
        
        quitButton?.onClick.AddListener(QuitGame);
        toggleFullscreen?.onValueChanged.AddListener(SetFullscreen);
    }
    //Open🚀🚀🚀🚀🚀🚀🚀🚀
    private void OpenSettings() => settingsPanel.SetActive(true);

    private void OpenCharacterSelect()
    {
        mainPanel.SetActive(false);
        characterSelectPanel.SetActive(true);
    }

    private void CloseCharacterSelect()
    {
        characterSelectPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
    private void OpenCredits() => creditsPanel.SetActive(true);
    private void OpenDisplay() => displaySettingsPanel.SetActive(true);
    private void OpenInput() => inputSettingsPanel.SetActive(true);
    private void AudioAndLanguage() => audioAndLanguageSettingsPanel.SetActive(true);

    //Close🚀🔥🔥🔥🔥🔥🔥🔥
    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    private void CloseCredits()
    {
        creditsPanel.SetActive(false);
        mainPanel.SetActive(true);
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

    //Other Actions🚀🔥🔥🔥🚀
    
    private void LoadLevel() => SceneManager.LoadScene(SceneToLoad);
    private void QuitGame() => Application.Quit();
    private void SetFullscreen(bool isFullscreen) => Screen.fullScreen = isFullscreen;

    private void ClosePanel()
    {
        if(settingsPanel.activeInHierarchy || creditsPanel.activeInHierarchy)
        {
            mainPanel.SetActive(false);
        }

        if (displaySettingsPanel.activeInHierarchy || inputSettingsPanel.activeInHierarchy || audioAndLanguageSettingsPanel.activeInHierarchy)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void Update()
    {
        ClosePanel();
    }
}