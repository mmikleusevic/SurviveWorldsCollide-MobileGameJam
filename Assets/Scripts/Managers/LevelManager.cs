using System.Collections;
using Extensions;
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

        public void LoadSceneByName(string sceneName)
        {
            StartCoroutine(LoadScene(sceneName));
        }
        
        private IEnumerator LoadScene(string sceneName)
        {
            if (EnemyManager.Instance) EnemyManager.Instance.ClearAllPools();
            if (ObjectPool.Instance) ObjectPool.Instance.ClearAllPools();
            
            Scene currentScene = SceneManager.GetActiveScene();
    
            yield return SceneManager.UnloadSceneAsync(currentScene);
            AsyncOperation menuLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            while (!menuLoad.isDone) yield return null;
            
            Scene newScene = SceneManager.GetSceneByName(sceneName);
            SceneManager.SetActiveScene(newScene);
        }
    }
}