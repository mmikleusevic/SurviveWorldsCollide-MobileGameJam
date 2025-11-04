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
            Time.timeScale = isPaused ? 0 : 1;
            
            return isPaused;
        }

        public void Win()
        {
            OnWin?.Invoke();
        }
        
        public void Lose()
        {
            OnLose?.Invoke();
        }
    }
}