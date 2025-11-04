using System;
using Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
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
        GameManager.Instance.OnGameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnGameOver -= OnGameOver;
    }

    private void OnGameOver(bool win)
    {
        if (win) OnWin();
        else OnLose();
    }

    private void OnWin()
    {
        gameOverImage.sprite = winSprite;
        gameOverText.text = "YOU WIN!";
    }

    private void OnLose()
    {
        gameOverImage.sprite = loseSprite;
        gameOverText.text = "YOU LOSE!";
    }
}
