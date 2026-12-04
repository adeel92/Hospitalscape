using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;
using CustomVibrations;

namespace Isometric.UI
{
    [RequireComponent(typeof(Image))]
    public class SlideButtonUI : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] float m_OnOffDuration;
        [SerializeField] RectTransform m_ToggleHolder;
        [SerializeField] Vector2 m_ToggleOnPosition;
        [SerializeField] Vector2 m_ToggleOffPosition;
        [SerializeField] Image m_ToggleOnImage, m_ToggleOffImage;
        [SerializeField] Image m_Fill;
        [SerializeField] float m_FillOnValue;
        [SerializeField] float m_FillOffValue;
        [SerializeField] bool m_IgnoreTimeScale = false;
        
        [Space]
        public UnityEvent OnToggleOn;
        public UnityEvent OnToggleOff;

        bool m_IsOn = false;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (m_IsOn)
            {
                SetOff();
            }
            else
            {
                SetOn();
            }
        }

        public void SetOn(bool callEvent = true)
        {
            m_IsOn = true;
            m_ToggleHolder.DOKill();
            m_ToggleHolder.DOAnchorPos(m_ToggleOnPosition, m_OnOffDuration).SetUpdate(m_IgnoreTimeScale);
            m_Fill.DOKill();
            m_Fill.DOFillAmount(m_FillOnValue, m_OnOffDuration).SetUpdate(m_IgnoreTimeScale);
            m_ToggleOnImage.DOKill();
            m_ToggleOnImage.DOFade(1f, m_OnOffDuration).SetUpdate(m_IgnoreTimeScale);

            if (callEvent)
            {
                OnToggleOn?.Invoke();   
                VibrationManager.Play(HapticType.VibrationToggleOn);
            }
        }

        public void SetOff(bool callEvent = true)
        {
            m_IsOn = false;
            m_ToggleHolder.DOKill();
            m_ToggleHolder.DOAnchorPos(m_ToggleOffPosition, m_OnOffDuration).SetUpdate(m_IgnoreTimeScale);
            m_Fill.DOKill();
            m_Fill.DOFillAmount(m_FillOffValue, m_OnOffDuration).SetUpdate(m_IgnoreTimeScale);
            m_ToggleOnImage.DOKill();
            m_ToggleOnImage.DOFade(0f, m_OnOffDuration).SetUpdate(m_IgnoreTimeScale);

            if(callEvent) OnToggleOff?.Invoke();
        }
    }
}
