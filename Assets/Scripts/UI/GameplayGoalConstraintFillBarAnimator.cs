using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Isometric.UI
{
    public class GameplayGoalConstraintFillBarAnimator : MonoBehaviour
    {
        [SerializeField] Image m_FillBarImage;
        [SerializeField] Color m_FillBarNeutralColor;
        [SerializeField] Color m_FillBarAlarmingColor;
        [SerializeField] Color m_FillBarCriticalColor;
        [SerializeField] float m_ColorChangeDuration = 0.25f;

        private Tweener m_FillColorTween;

        public void ApplyNeutralColor()
        {
            if(m_FillColorTween != null)
            {
                m_FillColorTween.Kill();
                m_FillColorTween = null;
            }

            m_FillColorTween = m_FillBarImage.DOColor(m_FillBarNeutralColor, m_ColorChangeDuration);
        }

        public void ApplyAlarmingColor()
        {
            if(m_FillColorTween != null)
            {
                m_FillColorTween.Kill();
                m_FillColorTween = null;
            }

            m_FillColorTween = m_FillBarImage.DOColor(m_FillBarAlarmingColor, m_ColorChangeDuration);
        }

        public void ApplyCriticalColor()
        {
            if(m_FillColorTween != null)
            {
                m_FillColorTween.Kill();
                m_FillColorTween = null;
            }

            m_FillColorTween = m_FillBarImage.DOColor(m_FillBarCriticalColor, m_ColorChangeDuration);
        }
    }
}