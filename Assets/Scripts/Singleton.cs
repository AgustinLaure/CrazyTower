// Warning: esta clase Singleton<T> no se usa y no está correctamente, conviene eliminarla.
public abstract class Singleton<T> where T : class, new()
{
    private static T instance = null;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
            }

            return instance;
        }
        private set { }
    }
}
