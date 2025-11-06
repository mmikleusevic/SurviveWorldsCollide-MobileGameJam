using System;
using System.Collections;
using Managers;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject optionsPanel;

    [SerializeField] private AudioClip quitSound;
    [SerializeField] private AudioClip[] menuMusic;
    
    private void Start()
    {
        StartCoroutine(PlayMusicSequence());
    }

    private IEnumerator PlayMusicSequence()
    {
        foreach (AudioClip clip in menuMusic)
        {
            SoundManager.Instance.PlayMusic(clip);
            yield return new WaitForSeconds(clip.length);
        }

        yield return PlayMusicSequence();
    }

    private void OnEnable()
    {
        playButton.onClick.AddListener(PlayGame);
        optionsButton.onClick.AddListener(OpenOptions);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(PlayGame);
        optionsButton.onClick.RemoveListener(OpenOptions);
        quitButton.onClick.RemoveListener(QuitGame);
    }

    private void PlayGame()
    {
        SoundManager.Instance.PlayConfirmSound();
        LevelManager.Instance.LoadSceneByName("Marin");
    }
    
    private void OpenOptions()
    {
        SoundManager.Instance.PlayConfirmSound();
        optionsPanel.SetActive(true);
    }

    private void QuitGame()
    {
        StartCoroutine(Quit());
    }

    private IEnumerator Quit()
    {
        SoundManager.Instance.PlaySfx(quitSound);
        
        yield return new WaitForSeconds(1f);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
