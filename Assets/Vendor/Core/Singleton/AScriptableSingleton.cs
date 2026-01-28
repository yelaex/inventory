using UnityEngine;

namespace Core
{
	abstract public class AScriptableSingleton<T> : ScriptableObject
		where T : ScriptableObject
	{
		static private T _instance;

		[SerializeField]
		private T _this;

		static public T __()
		{
			return _instance;
		}

		private void OnEnable()
		{
			_instance = _this;
		}
	}
}
