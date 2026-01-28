using UnityEngine;
using Core;

namespace GameFrame
{
	[CreateAssetMenu(fileName = "Repositories", menuName = "Game Frame/Core/Repositories", order = 51)]
	public class Repositories : ScriptableObject
	{
		[SerializeField]
		private ScriptableObject[] _items;

		public T Get<T>()
			where T : ScriptableObject
		{
			foreach(ScriptableObject item in _items)
			{
				if(item is T)
				{
					return (T)item;
				}
			}
			Debug.LogError($"You are mising repository: {typeof(T)}");
			return null;
		}
	}
}

