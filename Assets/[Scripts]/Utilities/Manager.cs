using UnityEngine;

public abstract class Manager<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }

    [SerializeField]
    private SingletonMode Mode;

    protected virtual void Awake()
    {
        if (Mode == SingletonMode.None)
        {
            return;
        }

        if (Instance == null)
        {
            Instance = this as T;
            if (Mode == SingletonMode.PersistentSingleton)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public enum SingletonMode
    {
        None,
        SingletonOnly,
        PersistentSingleton
    }
}