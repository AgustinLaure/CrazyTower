using UnityEngine;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance = null;
    [SerializeField] bool dontDestroyOnLoad = true;

    // Suggestion: hay un bloque grande de codigo comentado abajo; conviene eliminarlo para no dejar codigo muerto. Ademas 'private set { }' es innecesario en una propiedad de solo lectura.
    public static T Instance
    {
        get { return instance; }
        private set { }
        //get
        //{
        //    if (instance == null)
        //    {
        //        GameObject selfObj = new GameObject();
        //        instance = selfObj.AddComponent<T>();
        //    }
        //
        //    return instance;
        //}
        //
        //private set { }
    }
    private void Awake()
    {
        if (instance == null || instance == this)
        {
            instance = this as T;

            if (dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }

            OnAwaken();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
            OnDestroyed();
        }
    }

    protected virtual void OnAwaken()
    {

    }

    protected virtual void OnDestroyed()
    {

    }
}
