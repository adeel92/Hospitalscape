using System.Collections;
using System.Collections.Generic;
using Isometric.Sound;
using UnityEngine;

namespace Isometric.Environment
{
    public class DoorAnimatorController : MonoBehaviour
    {
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");

        [SerializeField] Animator m_DoorAnimator;
        [SerializeField] AudioSource m_DoorAudioSource;
        [SerializeField] AudioClip m_DoorOpeningAudioClip;
        [SerializeField] AudioClip m_DoorClosingAudioClip;


        public void OpenDoor()
        {
            m_DoorAnimator.SetBool(IsOpen, true);
            m_DoorAudioSource.Stop();
            m_DoorAudioSource.clip = m_DoorOpeningAudioClip;
            m_DoorAudioSource.Play();
        }

        public void CloseDoor()
        {
            m_DoorAnimator.SetBool(IsOpen, false);
            m_DoorAudioSource.Stop();
            m_DoorAudioSource.clip = m_DoorClosingAudioClip;
            m_DoorAudioSource.Play();
        }
    }
}
