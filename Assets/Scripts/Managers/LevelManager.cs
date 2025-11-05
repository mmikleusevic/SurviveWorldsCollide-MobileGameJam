using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void LoadGame()
        {
            StartCoroutine(LoadGameScene());
        }

        private IEnumerator LoadGameScene()
        {
            AsyncOperation gameLoad = SceneManager.LoadSceneAsync("Marin", LoadSceneMode.Additive);
            yield return gameLoad;
        
            yield return SceneManager.UnloadSceneAsync("MainMenu");

            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Marin"));
        }
    
        public void ReturnToMenu()
        {
            StartCoroutine(ReturnToMenuRoutine());
        }

        private IEnumerator ReturnToMenuRoutine()
        {
            AsyncOperation menuLoad = SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
            yield return menuLoad;
        
            yield return SceneManager.UnloadSceneAsync("GameScene");

            SceneManager.SetActiveScene(SceneManager.GetSceneByName("MainMenu"));
        }
    }
}