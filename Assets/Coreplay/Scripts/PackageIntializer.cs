using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PackageIntializer : MonoBehaviour
{
    private static PackageIntializer instance;

    [SerializeField] bool initializeAutomatically = true;
    [SerializeField] UnityEvent OnIntializationComplete;

    private bool isInInitialization = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator Start()
    {
        if (initializeAutomatically)
        {
            yield return new WaitForSeconds(1);
            Intialize();
        }
    }

    public void Intialize()
    {
        if (isInInitialization) return;

        isInInitialization = true;
        if (!AdManager.IsSetInitializeAutomatically())
        {
            AdManager.Initialize((admobSuccess, maxSuccess) =>
            {
                if (!FirebaseManager.IsSetInitializeAutomatically())
                {
                    FirebaseManager.Initialize((success) =>
                    {
                        isInInitialization = false;
                        OnIntializationComplete?.Invoke();
                    });
                }
                else
                {
                    isInInitialization = false;
                    OnIntializationComplete?.Invoke();
                }
            });
        }
        else
        {
            if (!FirebaseManager.IsSetInitializeAutomatically())
            {
                FirebaseManager.Initialize((success) =>
                {
                    isInInitialization = false;
                    OnIntializationComplete?.Invoke();
                });
            }
            else
            {
                isInInitialization = false;
                OnIntializationComplete?.Invoke();
            }
        }
    }
}
