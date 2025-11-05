using System;
using Managers;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] public GameObject pausePanel;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private OptionsUI options;
    [SerializeField] private Button backToMainMenuButton;
    [SerializeField] private AudioClip pauseSound;
    
    private void Awake()
    {
        background.SetActive(false);
        pausePanel.SetActive(false);
    }
    
    private void OnEnable()
    {
        pauseButton.onClick.AddListener(TogglePause);
        resumeButton.onClick.AddListener(TogglePause);
        optionsButton.onClick.AddListener(OpenOptions);
        backToMainMenuButton.onClick.AddListener(BackToMainMenu);
    }

    private void OnDisable()
    {
        pauseButton.onClick.RemoveListener(TogglePause);
        resumeButton.onClick.RemoveListener(TogglePause);
        optionsButton.onClick.RemoveListener(OpenOptions);
        backToMainMenuButton.onClick.RemoveListener(BackToMainMenu);
    }
    
    private void TogglePause()
    {
        bool isPaused = GameManager.Instance.TogglePause();
        background.SetActive(isPaused);
        pausePanel.SetActive(isPaused);
    }

    private void OpenOptions()
    {
        options.gameObject.SetActive(true);
    }

    private void BackToMainMenu()
    {
        GameManager.Instance.TogglePause();
        LevelManager.Instance.LoadSceneByName("MainMenu");
    }
}
