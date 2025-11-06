using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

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
        [SerializeField] private AudioClip[] confirmSounds;
        
        private AudioClip lastMainMusic;
        private float lastMainMusicTime;
        
        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            float musicVolume = PlayerPrefs.GetFloat(VOLUME, 1f);
            SetVolume(musicVolume);
    
            float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME, 1f);
            SetSfxVolume(sfxVolume);
        }

        public void PlayConfirmSound()
        {
            AudioClip confirmClip = confirmSounds[Random.Range(0, confirmSounds.Length)];
            PlaySfx(confirmClip);
        }

        public void PlayMusic(AudioClip clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }

        public void PlaySoundMuteOther(AudioClip clip)
        {
            StartCoroutine(MuteUnmuteSFX());
            musicSource.Stop();
            musicSource.PlayOneShot(clip, 1);
        }

        private IEnumerator MuteUnmuteSFX()
        {
            sfxSource.mute = true;
            
            yield return new WaitForSeconds(1f);
            
            sfxSource.mute = false;
        }
        
        public void PlayPauseMusic(AudioClip pauseClip)
        {
            lastMainMusic = musicSource.clip;
            lastMainMusicTime = musicSource.time;
            
            musicSource.clip = pauseClip;
            musicSource.Play();
        }

        public void PlayMainMusic()
        {
            musicSource.clip = lastMainMusic;
            musicSource.time = lastMainMusicTime;
            musicSource.Play();
        }

        public void PlaySfx(AudioClip clip)
        {
            float pitch = Random.Range(0.8f, 1.2f);
            
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip);
        }
        
        public void SetVolume(float volume)
        {
            musicSource.volume = volume;
            PlayerPrefs.SetFloat(VOLUME, volume);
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
