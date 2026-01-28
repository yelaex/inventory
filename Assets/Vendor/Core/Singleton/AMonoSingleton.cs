using System;
using UnityEngine;

namespace Core
{
	abstract public class AMonoSingleton<T> : MonoBehaviour
		where T : Component
	{
		static public event Action<T> OnInstantiate;

		static private T _instance;
		static public T __()
		{
			if(_instance == null)
			{
				_instance = GameObject.FindAnyObjectByType<T>();
				OnInstantiate?.Invoke(_instance);
			}
			return _instance;
		}

		static public bool Exists => _instance != null;
	}
}
