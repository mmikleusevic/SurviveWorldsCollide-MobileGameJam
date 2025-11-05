using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Boot : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(LoadScenesAndUnloadCurrent());
    }

    private IEnumerator LoadScenesAndUnloadCurrent()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        
        AsyncOperation loaderOp = SceneManager.LoadSceneAsync("SceneLoader", LoadSceneMode.Additive);
        AsyncOperation mainMenuOp = SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);

        while (!loaderOp.isDone || !mainMenuOp.isDone) yield return null;
        
        Scene mainMenuScene = SceneManager.GetSceneByName("MainMenu");
        SceneManager.SetActiveScene(mainMenuScene);
        
        yield return SceneManager.UnloadSceneAsync(currentScene);
    }
}