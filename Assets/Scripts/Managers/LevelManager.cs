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
            Scene scene = SceneManager.GetActiveScene();
            
            AsyncOperation gameLoad = SceneManager.LoadSceneAsync("Marin", LoadSceneMode.Additive);
            yield return gameLoad;
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Marin"));
        
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    
        public void ReturnToMenu()
        {
            StartCoroutine(ReturnToMenuRoutine());
        }

        private IEnumerator ReturnToMenuRoutine()
        {
            Scene scene = SceneManager.GetActiveScene();
            
            AsyncOperation menuLoad = SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
            yield return menuLoad;
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("MainMenu"));
        
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}