using System;
using Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private Sprite winSprite;
    [SerializeField] private Sprite loseSprite;

    [SerializeField] private GameObject gameOverPanel;
    
    [SerializeField] private Image gameOverImage;
    [SerializeField] private TextMeshProUGUI gameOverText;

    [SerializeField] private Button restartButton;
    [SerializeField] private Button backToMainMenuButton;

    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    private void OnEnable()
    {
        GameManager.Instance.OnWin += OnWin;
        GameManager.Instance.OnLose += OnLose;
        restartButton.onClick.AddListener(LoadGame);
        backToMainMenuButton.onClick.AddListener(BackToMainMenu);
    }

    private void OnDisable()
    {
        GameManager.Instance.OnWin -= OnWin;
        GameManager.Instance.OnLose -= OnLose;
        restartButton.onClick.RemoveListener(LoadGame);
        backToMainMenuButton.onClick.RemoveListener(BackToMainMenu);
    }

    private void OnWin()
    {
        background.SetActive(true);
        gameOverPanel.SetActive(true);
        
        gameOverImage.sprite = winSprite;
        gameOverText.text = "YOU WIN!";
        gameOverText.color = Color.black;
    }

    private void OnLose()
    {
        background.SetActive(true);
        gameOverPanel.SetActive(true);
        
        gameOverImage.sprite = loseSprite;
        gameOverText.text = "YOU LOSE!";
        gameOverText.color = Color.white;
    }

    private void LoadGame()
    {
        SoundManager.Instance.PlayConfirmSound();
        LevelManager.Instance.LoadSceneByName("Marin");
    }

    private void BackToMainMenu()
    {
        GameManager.Instance.TogglePause();
        
        SoundManager.Instance.PlayConfirmSound();
        
        LevelManager.Instance.LoadSceneByName("MainMenu");
    }
}