using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using Isometric.Data;

namespace Isometric.Tutorial
{
    public class SpecificHintTarget : MonoBehaviour
    {
        [SerializeField] SpecficHintTargetType m_HintTargetType;
        [SerializeField] bool m_HasMenualInsertion;

        [SerializeField] bool m_HasTapOffset;
        [ShowIf(nameof(m_HasTapOffset))]
        [SerializeField] Vector3 m_TapOffset;

        [SerializeField] bool m_HasDragEndOffset;
        [ShowIf(nameof(m_HasDragEndOffset))]
        [SerializeField] Vector3 m_DrageEndPointOffset;

        [SerializeField] bool m_HasOrderInType;
        [ShowIf(nameof(m_HasOrderInType))]
        [SerializeField] DataConsumable m_OrderInType;
        [SerializeField, ShowIf(nameof(m_HasOrderInType)), ReadOnly] 
        bool m_OrderInTypeAvailable;

        [SerializeField] bool m_HasOrderOutType;
        [ShowIf(nameof(m_HasOrderOutType))]
        [SerializeField] DataConsumable m_OrderOutType;
        [SerializeField, ShowIf(nameof(m_HasOrderOutType)), ReadOnly] 
        bool m_OrderOutTypeAvailable;


        private void Start()
        {
            if (!m_HasMenualInsertion)
            {
                InsertIntoSpecficHintManager();
            }
        }

        public void InsertIntoSpecficHintManager()
        {
            SpecificHintManager.InsertHintTarget(this);
        }

        public void ResetCheckers()
        {
            SpecificHintManager.ResetCheckers();
        }

        public SpecficHintTargetType GetHintTargetType()
        {
            return m_HintTargetType;
        }

        public bool HasTapOffset()
        {
            return m_HasTapOffset;
        }

        public Vector3 GetTapOffset()
        {
            return m_TapOffset;
        }

        public bool HasDragEndPointOffset()
        {
            return m_HasDragEndOffset;
        }

        public Vector3 GetDragEndPointOffset()
        {
            return m_DrageEndPointOffset;
        }

        #region Order In

        public bool HasOrderInType()
        {
            return m_HasOrderInType;
        }

        public DataConsumable GetOrderInType()
        {
            if (HasOrderInType())
            {
                return m_OrderInType;
            }
            else
            {
                return null;
            }
        }

        public void SetOrderInTypeAvailable(bool value)
        {
            if (HasOrderInType())
            {
                m_OrderInTypeAvailable = value;
            }
            else
            {
                m_OrderInTypeAvailable = false;
            }
        }

        public bool IsOrderInTypeAvailable()
        {
            if (HasOrderInType())
            {
                return m_OrderInTypeAvailable;
            }
            else
            {
                return false;
            }
        }
        #endregion


        #region Order Out
        public bool HasOrderOutType()
        {
            return m_HasOrderOutType;
        }

        public DataConsumable GetOrderOutType()
        {
            if (HasOrderOutType())
            {
                return m_OrderOutType;
            }
            else
            {
                return null;
            }
        }

        public void SetOrderOutTypeAvailable(bool value)
        {
            if (HasOrderOutType())
            {
                m_OrderOutTypeAvailable = value;
            }
            else
            {
                m_OrderOutTypeAvailable = false;
            }
        }

        public bool IsOrderOutTypeAvailable()
        {
            if (HasOrderOutType())
            {
                return m_OrderOutTypeAvailable;
            }
            else
            {
                return false;
            }
        }
        #endregion
    }


    public enum SpecficHintTargetType
    {
        Player, MainService, Station, StationDragged, ReceptionCounter
    }
}
