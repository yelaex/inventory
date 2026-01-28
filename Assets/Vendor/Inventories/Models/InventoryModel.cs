using Items;
using System;
using UnityEngine;
using Core;
namespace Inventories
{
	[Serializable]
	public class InventoryModel
	{
		[SerializeField]
		private int _cellsCnt;
		public int CellsCnt => _cellsCnt;
		[SerializeField]
		private InventoryItemModel[] _items;
		public InventoryItemModel[] Items => _items;
		public bool HaveItems => Items != null && Items.Length > 0;

		public void AddItem(
			InventoryItemModel inventoryItemModel
			)
		{
			_items = AUtils.ArrayPush<InventoryItemModel>(_items, inventoryItemModel);
		}

		public void RemoveItem(
			InventoryItemModel inventoryItemModel
			)
		{
			_items = AUtils.ArrayRemove<InventoryItemModel>(_items, inventoryItemModel);
		}
	}
}
