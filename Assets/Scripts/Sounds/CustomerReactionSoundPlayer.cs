using System.Collections.Generic;
using UnityEngine;

namespace Isometric.Sound
{
    public class CustomerReactionSoundPlayer : MonoBehaviour
    {
        [SerializeField] AudioSource m_AudioSource;

        [Header("---Happy Reaction---")]
        [SerializeField] List<ClipInfo> m_HappyAudioClips = new();

        [Header("---Sad Reaction---")]
        [SerializeField] List<ClipInfo> m_SadAudioClips = new();

        [Header("---Angry Reaction---")]
        [SerializeField] List<ClipInfo> m_AngryAudioClips = new();


        public void PlayRandomHappyReactionAudio()
        {
            if (SoundManager.IsSoundOn)
            {
                ClipInfo clipInfo = m_HappyAudioClips[Random.Range(0, m_HappyAudioClips.Count)];
                m_AudioSource.Stop();
                m_AudioSource.clip = clipInfo.Clip;
                m_AudioSource.volume = clipInfo.Volume;
                m_AudioSource.Play();
            }
        }

        public void PlayRandomSadReactionAudio()
        {
            if (SoundManager.IsSoundOn)
            {
                ClipInfo clipInfo = m_SadAudioClips[Random.Range(0, m_SadAudioClips.Count)];
                m_AudioSource.Stop();
                m_AudioSource.clip = clipInfo.Clip;
                m_AudioSource.volume = clipInfo.Volume;
                m_AudioSource.Play();
            }
        }

        public void PlayRandomAngryReactionAudio()
        {
            if (SoundManager.IsSoundOn)
            {
                ClipInfo clipInfo = m_AngryAudioClips[Random.Range(0, m_AngryAudioClips.Count)];
                m_AudioSource.Stop();
                m_AudioSource.clip = clipInfo.Clip;
                m_AudioSource.volume = clipInfo.Volume;
                m_AudioSource.Play();
            }
        }

        [System.Serializable]
        private class ClipInfo
        {
            public AudioClip Clip;
            public float Volume;
        }
    }
}
