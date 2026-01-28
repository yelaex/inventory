namespace Core
{
	abstract public class ASingleton<T>
		where T : new()
	{
		static protected T _instance;
		static public T __()
		{
			if (_instance == null)
			{
				_instance = new T();
			}
			return _instance;
		}
	}
}
