using System;
using System.Collections;
using UnityEngine;

namespace Managers
{
    // Only used for music, not SFX
    public class SoundManager : MonoBehaviour
    {
        private const string VOLUME = "VOLUME";
        private const string SFX_VOLUME = "SFX_VOLUME";
        
        public static SoundManager Instance { get; private set; }

        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        
        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            float volume = PlayerPrefs.GetFloat(VOLUME);
            SetVolume(volume);
            
            float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME);
            SetSfxVolume(sfxVolume);
        }

        public void PlayMusic(AudioClip clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
        
        public void SetVolume(float volume)
        {
            musicSource.volume = volume;   
            PlayerPrefs.SetFloat(VOLUME, musicSource.volume);
        }
 
        public float GetVolume()
        {
            return musicSource.volume;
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
