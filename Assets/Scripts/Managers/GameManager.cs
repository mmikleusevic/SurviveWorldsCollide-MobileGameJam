using System;
using UnityEngine;
using Player;

namespace Managers
{
    public class GameManager : MonoBehaviour
    {
        public event Action OnWin;
        public event Action OnLose;
        
        public static GameManager Instance { get; private set; }

        public Player.Player Player { get; private set; }
        
        private bool isPaused;
        
        [SerializeField] private AudioClip pauseMusic;
        
        private void Awake()
        {
            Instance = this;
        }

        public void SetPlayer(Player.Player player)
        {
            Player = player;
        }
        
        public bool TogglePause()
        {
            isPaused = !isPaused;
            
            if (isPaused)
            {
                Time.timeScale = 0;
                StartCoroutine(SoundManager.Instance.FadeToPauseMusic(pauseMusic));
            }
            else
            {
                Time.timeScale = 1;
                StartCoroutine(SoundManager.Instance.FadeToMainMusic());
            }
            
            return isPaused;
        }

        public void Win()
        {
            Time.timeScale = 0;
            OnWin?.Invoke();
        }
        
        public void Lose()
        {
            Time.timeScale = 0;
            OnLose?.Invoke();
        }
    }
}