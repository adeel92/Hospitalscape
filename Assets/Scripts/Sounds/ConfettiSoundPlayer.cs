
using System.Collections;
using UnityEngine;

namespace Isometric.Sound
{
    public class ConfettiSoundPlayer : MonoBehaviour
    {
        [SerializeField] AudioSource m_AudioSource;
        [SerializeField] AudioClip m_AudioClip;
        [SerializeField] float m_DelayBeforeNextBurst = 5f;

        Coroutine m_SoundCoroutine;

        public void StartConfettiSound()
        {
            StopConfettiSound();

            m_SoundCoroutine = StartCoroutine(PlayConfettiSoundRoutine());
        }

        public void StopConfettiSound()
        {
            if (m_SoundCoroutine != null)
            {
                StopCoroutine(m_SoundCoroutine);
                m_SoundCoroutine = null;
            }
        }

        private void OnDisable()
        {
            StopConfettiSound();
        }

        private IEnumerator PlayConfettiSoundRoutine()
        {
            while (true)
            {
                if (m_AudioSource != null && m_AudioClip != null)
                    m_AudioSource.PlayOneShot(m_AudioClip);

                yield return new WaitForSecondsRealtime(m_DelayBeforeNextBurst);
            }
        }
    }
}