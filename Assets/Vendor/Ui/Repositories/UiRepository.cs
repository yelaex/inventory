using Core;
using UnityEngine;

namespace Ui
{
	[CreateAssetMenu(fileName = "UiRepository", menuName = "Game Frame/Repositories/UiRepository", order = 51)]
	public class UiRepository : ScriptableObject
	{
		[SerializeField]
		private GameObject[] _items;

		public T Get<T>()
			where T : Component
		{
			if (_items == null)
				return null;
			foreach(GameObject item in _items)
			{
				T existComponent = item.GetComponent<T>();
				if(existComponent != null)
				{
					return existComponent;
				}
			}
			Debug.LogError($"Can't find {typeof(T)} in UiRepository");
			return null;
		}
	}
}
