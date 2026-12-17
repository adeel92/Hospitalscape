using System.Collections.Generic;
using Arc;
using DG.Tweening;
using Isometric.Environment;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Isometric.UI
{
    public class GameplayStarAndKeyCollector : MonoBehaviour
    {
        [Header("---Tween Info---")]
        [SerializeField] float m_TweenDuration = 1f;
        [SerializeField] Ease m_TweenEaseType = Ease.Linear;
        [SerializeField] PathType m_TweenPathType;

        [Header("---Star Setup---")]
        [SerializeField] RectTransform m_CollectedStarTransform;
        [SerializeField] RectTransform m_StarEndPointTransform;
        [SerializeField] PlayDoTweenSequence m_StarEnablingSequence;
        [SerializeField] PlayDoTweenSequence m_StarTraversingSequence;
        [SerializeField] PlayDoTweenSequence m_StarEndPointSequence;
        [SerializeField] List<Transform> m_StarPathway;
        [SerializeField] UnityEvent m_OnStarCollectionStart;
        [SerializeField] UnityEvent m_OnStarCollectionEnd;
        [SerializeField] AudioSource m_StarEnablingAudioSource;

        [Header("---Key1 Setup---")]
        [SerializeField] RectTransform m_CollectedKey1Transform;
        [SerializeField] RectTransform m_Key1EndPointTransform;
        [SerializeField] PlayDoTweenSequence m_Key1EnablingSequence;
        [SerializeField] PlayDoTweenSequence m_Key1TraversingSequence;
        [SerializeField] PlayDoTweenSequence m_Key1EndPointSequence;
        [SerializeField] List<Transform> m_Key1Pathway;
        [SerializeField] UnityEvent m_OnKey1CollectionStart;
        [SerializeField] UnityEvent m_OnKey1CollectionEnd;

        [Header("---Key2 Setup---")]
        [SerializeField] RectTransform m_CollectedKey2Transform;
        [SerializeField] RectTransform m_Key2EndPointTransform;
        [SerializeField] PlayDoTweenSequence m_Key2EnablingSequence;
        [SerializeField] PlayDoTweenSequence m_Key2TraversingSequence;
        [SerializeField] PlayDoTweenSequence m_Key2EndPointSequence;
        [SerializeField] List<Transform> m_Key2Pathway;
        [SerializeField] UnityEvent m_OnKey2CollectionStart;
        [SerializeField] UnityEvent m_OnKey2CollectionEnd;

        [Space]
        [SerializeField] AudioSource m_CollectorEnableAudioSource;
        [SerializeField] AudioSource m_CollectorEndPointAudioSource;


        #region Star
        public void StartStarCollection(MainServiceController targetMainServiceController)
        {
            m_CollectedStarTransform.gameObject.SetActive(false);
            m_CollectedStarTransform.position = targetMainServiceController.transform.position;
            m_CollectedStarTransform.gameObject.SetActive(true);
            
            if(m_StarEnablingSequence != null)
            {
                m_StarEnablingSequence.PlaySequence(StartStarTraverse);
            }
            else
            {
                StartStarTraverse();
            }

            if(m_StarEnablingAudioSource != null)
            {
                m_StarEnablingAudioSource.Play();
            }
            PlayEnableSound();
        }
        private void StartStarTraverse()
        {
            m_OnStarCollectionStart?.Invoke();

            if(m_StarTraversingSequence != null)
            {
                m_StarTraversingSequence.PlaySequence();
            }

            m_CollectedStarTransform.DOPath(GetPath(m_CollectedStarTransform, m_StarPathway, m_StarEndPointTransform), m_TweenDuration, m_TweenPathType, PathMode.Full3D, 5).SetEase(m_TweenEaseType).OnComplete(() =>
            {
                if(m_StarEndPointSequence != null)
                {
                    m_StarEndPointSequence.PlaySequence();
                }
                m_OnStarCollectionEnd?.Invoke();
                PlayEndPointSound();
            });
        }
        #endregion

        #region Key 1
        public void StartKey1Collection(MainServiceController targetMainServiceController)
        {
            m_CollectedKey1Transform.gameObject.SetActive(false);
            m_CollectedKey1Transform.position = targetMainServiceController.transform.position;
            m_CollectedKey1Transform.gameObject.SetActive(true);

            Debug.Log($"ADEEL StartKey1Collection: {m_CollectedKey1Transform.GetChild(0).GetComponent<Image>().sprite.name}");
            
            if(m_Key1EnablingSequence != null)
            {
                m_Key1EnablingSequence.PlaySequence(StartKey1Traverse);
            }
            else
            {
                StartKey1Traverse();
            }
            PlayEnableSound();
        }
        private void StartKey1Traverse()
        {
            m_OnKey1CollectionStart?.Invoke();

            if(m_Key1TraversingSequence != null)
            {
                m_Key1TraversingSequence.PlaySequence();
            }

            m_CollectedKey1Transform.DOPath(GetPath(m_CollectedKey1Transform, m_Key1Pathway, m_Key1EndPointTransform), m_TweenDuration, m_TweenPathType, PathMode.Full3D, 5).SetEase(m_TweenEaseType).OnComplete(() =>
            {
                if(m_Key1EndPointSequence != null)
                {
                    m_Key1EndPointSequence.PlaySequence();
                }
                m_OnKey1CollectionEnd?.Invoke();
                PlayEndPointSound();
            });
        }
        #endregion

        #region Key 2
        public void StartKey2Collection(MainServiceController targetMainServiceController)
        {
            m_CollectedKey2Transform.gameObject.SetActive(false);
            m_CollectedKey2Transform.position = targetMainServiceController.transform.position;
            m_CollectedKey2Transform.gameObject.SetActive(true);
            
            Debug.Log($"ADEEL StartKey2Collection: {m_CollectedKey2Transform.GetChild(0).GetComponent<Image>().sprite.name}");
          
            if(m_Key2EnablingSequence != null)
            {
                m_Key2EnablingSequence.PlaySequence(StartKey2Traverse);
            }
            else
            {
                StartKey2Traverse();
            }
            PlayEnableSound();
        }
        private void StartKey2Traverse()
        {
            m_OnKey2CollectionStart?.Invoke();

            if(m_Key2TraversingSequence != null)
            {
                m_Key2TraversingSequence.PlaySequence();
            }

            m_CollectedKey2Transform.DOPath(GetPath(m_CollectedKey2Transform, m_Key2Pathway, m_Key2EndPointTransform), m_TweenDuration, m_TweenPathType, PathMode.Full3D, 5).SetEase(m_TweenEaseType).OnComplete(() =>
            {
                if(m_Key2EndPointSequence != null)
                {
                    m_Key2EndPointSequence.PlaySequence();
                }
                m_OnKey2CollectionEnd?.Invoke();
                PlayEndPointSound();
            });
        }
        #endregion

        private void PlayEnableSound()
        {
            if(m_CollectorEnableAudioSource != null && !m_CollectorEnableAudioSource.isPlaying)
            {
                m_CollectorEnableAudioSource.Play();
            }
        }
        private void PlayEndPointSound()
        {
            if(m_CollectorEndPointAudioSource != null)
            {
                m_CollectorEndPointAudioSource.Play();
            }
        }

        private Vector3[] GetPath(Transform startPoint, List<Transform> path, Transform endPoint)
        {
            List<Vector3> result = new();

            foreach (Transform point in path)
            {
                result.Add(new Vector3(point.position.x, point.position.y, 0));
            }
            result.Add(new Vector3(endPoint.position.x, endPoint.position.y, 0));

            return result.ToArray();
        }
    }
}
