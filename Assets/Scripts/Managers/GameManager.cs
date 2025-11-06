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
        [SerializeField] private AudioClip loseSound;
        [SerializeField] private AudioClip winSound;
        
        private void Awake()
        {
            Instance = this;
        }

        public void StartGame(Player.Player player)
        {
            Player = player;
            UpgradeManager.Instance.ShowUpgradePanel();
        }
        
        public bool TogglePause()
        {
            isPaused = !isPaused;
            
            if (isPaused)
            {
                Time.timeScale = 0;
                SoundManager.Instance.PlayPauseMusic(pauseMusic);
            }
            else
            {
                Time.timeScale = 1;
                SoundManager.Instance.PlayMainMusic();
            }
            
            return isPaused;
        }

        public void Win()
        {
            SoundManager.Instance.PlaySoundMuteOther(winSound);
            Time.timeScale = 0;
            OnWin?.Invoke();
        }
        
        public void Lose()
        {
            SoundManager.Instance.PlaySoundMuteOther(loseSound);
            Time.timeScale = 0;
            OnLose?.Invoke();
        }
    }
}