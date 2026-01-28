using Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using GameFrame;

namespace Ui
{
	public class UiFactory : AMonoSingleton<UiFactory>
	{
		[SerializeField]
		private Canvas _mainCanvas;

		private Dictionary<Type, MonoBehaviour> _cache;

		public T Get<T>(Settings settings = null)
			where T : MonoBehaviour
		{
			settings = settings == null ? new Settings() : settings;
			if (_exists<T>())
			{
				T item = _get<T>();
				if(settings.ShowOnTop)
				{
					item.transform.SetAsLastSibling();
				}
				return item;
			}
			T newInstance = Instantiate<T>(settings);
			_add<T>(newInstance);
			return newInstance;
		}

		public T GetExisting<T>()
			where T : MonoBehaviour
		{
			if (_exists<T>())
			{
				return _get<T>();
			}
			return null;
		}

		public T Instantiate<T>(Settings settings = null)
			where T : MonoBehaviour
		{
			T origin = (T)G.__().Repositories.Get<UiRepository>().Get<T>();
			T newInstance = Instantiate(origin,
				settings.Parent == null ? _mainCanvas.transform : settings.Parent
				);
			
			return newInstance;
		}

		private T _get<T>()
			where T : MonoBehaviour
		{
			return (T)_cache[typeof(T)];
		}

		private bool _exists<T>()
			where T : MonoBehaviour
		{
			return _cache != null && _cache.ContainsKey(typeof(T));
		}

		private void _add<T>(T item)
			where T : MonoBehaviour
		{
			if(_cache == null)
			{
				_cache = new Dictionary<Type, MonoBehaviour>();
			}
			_cache.Add(typeof(T), item);
		}

		public class Settings
		{
			public Transform Parent;
			public bool ShowOnTop = false;
		}
	}
}
