using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Managers
{
    // Only used for music, not SFX
    public class SoundManager : MonoBehaviour
    {
        private const string VOLUME = "VOLUME";
        private const string SFX_VOLUME = "SFX_VOLUME";
        
        public static SoundManager Instance { get; private set; }

        [SerializeField] private AudioSource pauseMusicSource;
        [SerializeField] private AudioSource mainMusicSource;
        [SerializeField] private AudioSource sfxSource;
        
        [SerializeField] private float transitionTime;
        
        private AudioClip currentMainMusic;
        private float mainMusicTime;
        private float userMusicVolume;
        
        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            userMusicVolume = PlayerPrefs.GetFloat(VOLUME, 1f);
            SetVolume(userMusicVolume);
    
            float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME, 1f);
            SetSfxVolume(sfxVolume);
        }
        
        public IEnumerator PlayMusic(AudioClip clip)
        {
            float startingVolume = mainMusicSource.volume;
            float endingVolume = 0;
            
            yield return StartCoroutine(SmoothChangeVolume(mainMusicSource, startingVolume, endingVolume));
            
            currentMainMusic = clip;
            mainMusicSource.clip = clip;
            mainMusicSource.Play();
            
            float tempVolume = startingVolume;
            startingVolume = mainMusicSource.volume;
            endingVolume = tempVolume;
            
            yield return StartCoroutine(SmoothChangeVolume(mainMusicSource, startingVolume, endingVolume));
        }
        
        private void PauseMainMusic()
        {
            if (!mainMusicSource.isPlaying) return;
            
            mainMusicTime = mainMusicSource.time;
            mainMusicSource.Pause();
        }

        private void ResumeMainMusic()
        {
            if (!currentMainMusic) return;
            
            mainMusicSource.clip = currentMainMusic;
            mainMusicSource.time = mainMusicTime;
            mainMusicSource.Play();
        }
        
        private void StopPauseMusic()
        {
            if (!pauseMusicSource.isPlaying) return;
            
            pauseMusicSource.Stop();
            pauseMusicSource.clip = null;
        }

        private IEnumerator SmoothChangeVolume(AudioSource source, float startingVolume, float endingVolume)
        {
            float timer = 0;

            while (timer < transitionTime)
            {
                float t = timer / transitionTime;
                source.volume = Mathf.Lerp(startingVolume, endingVolume, t);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            source.volume = endingVolume;
        }
        
        public IEnumerator FadeToPauseMusic(AudioClip pauseClip)
        {
            yield return StartCoroutine(SmoothChangeVolume(mainMusicSource, mainMusicSource.volume, 0f));

            PauseMainMusic();
            
            pauseMusicSource.clip = pauseClip;
            pauseMusicSource.volume = 0f;
            pauseMusicSource.Play();
            
            yield return StartCoroutine(SmoothChangeVolume(pauseMusicSource, 0f, userMusicVolume));
        }

        public IEnumerator FadeToMainMusic()
        {
            yield return StartCoroutine(SmoothChangeVolume(pauseMusicSource, pauseMusicSource.volume, 0f));

            StopPauseMusic();
            ResumeMainMusic();
            
            mainMusicSource.volume = 0f;
            yield return StartCoroutine(SmoothChangeVolume(mainMusicSource, 0f, userMusicVolume));
        }

        public void PlaySfx(AudioClip clip)
        {
            float pitch = Random.Range(0.8f, 1.2f);
            
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip);
        }
        
        public void SetVolume(float volume)
        {
            userMusicVolume = volume;
            mainMusicSource.volume = volume;
            pauseMusicSource.volume = volume;
            PlayerPrefs.SetFloat(VOLUME, volume);
        }
 
        public float GetVolume()
        {
            return userMusicVolume;
        }
        
        public void SetSfxVolume(float sfxVolume)
        {
            sfxSource.volume = sfxVolume;   
            PlayerPrefs.SetFloat(SFX_VOLUME, sfxSource.volume);
        }

        public float GetSfxVolume()
        {
            return sfxSource.volume;
        }
    }
}
