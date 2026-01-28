using System;
using Core;
using UnityEngine;

namespace Items
{
	public class Item : MonoBehaviour
	{
		[SerializeField]
		private ItemModel _itemModel;
		public ItemModel Model => _itemModel;

		private SpriteRenderer _sr;
		public Sprite Icon
		{
			get
			{
				if(Model.Icon == null)
				{
					if(_sr == null)
					{
						_sr = GetComponent<SpriteRenderer>();
					}
					return _sr.sprite;
				}
				return Model.Icon;
			}
		}
	}
}
