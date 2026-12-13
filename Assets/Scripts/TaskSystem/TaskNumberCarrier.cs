using UnityEngine;
using UnityEngine.Events;

namespace Isometric.TaskSystem
{
    /// <summary>
    /// This is responsible for carrying the task number
    /// </summary>
    public class TaskNumberCarrier : MonoBehaviour
    {
        [SerializeField] UnityEvent m_OnLatestTaskNumberShown;

        public void Setup(bool isLatestTask)
        {
            if (isLatestTask)
            {
                m_OnLatestTaskNumberShown?.Invoke();
            }
        }
    }
}
