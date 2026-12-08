
using System.Collections;
using UnityEngine;

namespace Isometric.Sound
{
    public class LoopSoundPlayer : MonoBehaviour
    {
        [SerializeField] AudioSource m_AudioSource;
        [SerializeField] AudioClip m_AudioClip;
        [SerializeField] float m_DelayBeforeFirstPlay = 0f;
        [SerializeField] float m_DelayBeforeNextPlay = 10f;
        [SerializeField] bool m_DoPlayOneShot = false;
        [Space, SerializeField] bool m_IgnoreTimescale = true;

        private Coroutine m_SoundCoroutine;

        public void StartLoopSound()
        {
            StopLoopSound();
            m_SoundCoroutine = StartCoroutine(PlayLoopSoundRoutine());
        }

        public void StopLoopSound()
        {
            if (m_SoundCoroutine != null)
            {
                StopCoroutine(m_SoundCoroutine);
                m_SoundCoroutine = null;
            }
        }

        private void OnDisable()
        {
            StopLoopSound();
        }

        private IEnumerator PlayLoopSoundRoutine()
        {
            if (m_AudioSource != null && m_AudioClip != null)
            {
                m_AudioSource.Stop();
                m_AudioSource.clip = m_AudioClip;
            }
            else
            {
                yield break;
            }

            yield return m_IgnoreTimescale ? new WaitForSecondsRealtime(m_DelayBeforeFirstPlay): new WaitForSeconds(m_DelayBeforeFirstPlay);
            while (true)
            {
                if (m_DoPlayOneShot)
                { 
                    m_AudioSource.PlayOneShot(m_AudioClip);
                }
                else
                {
                    m_AudioSource.Play();
                }
                yield return m_IgnoreTimescale ? new WaitForSecondsRealtime(m_DelayBeforeNextPlay): new WaitForSeconds(m_DelayBeforeNextPlay);
            }
        }
    }
}