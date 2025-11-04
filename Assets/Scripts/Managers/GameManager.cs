using System;
using UnityEngine;

namespace Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // public Health Player { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

        // public void SetPlayer(Player player)
        // {
        //     Player = player;
        // }
    }
}