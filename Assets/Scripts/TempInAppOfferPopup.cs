using Arc;
using UnityEngine;

public class TempInAppOfferPopup : MonoBehaviour
{
    [SerializeField] PlayDoTweenSequence m_OpeningSequence;
    [SerializeField] PlayDoTweenSequence m_ClosingSequence;
    [SerializeField] GameObject m_Popup;


    public void OpenPopup()
    {
        m_Popup.SetActive(true);
        if(m_OpeningSequence != null)
        {
            m_OpeningSequence.PlaySequence();
        }
    }

    public void ClosePopup()
    {
        if(m_ClosingSequence != null)
        {
            m_ClosingSequence.PlaySequence(() =>
            {
                m_Popup.SetActive(false);
            });
        }
    }
}
