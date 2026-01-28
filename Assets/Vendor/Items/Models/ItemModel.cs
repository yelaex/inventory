using System;
using UnityEngine;

namespace Items
{
	[Serializable]
	public class ItemModel
	{
		public ItemType ItemType;
		public ItemCategory ItemCategory;
		public string Label;
		public float Price;
		public Sprite Icon;
	}
}
