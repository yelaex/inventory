using UnityEngine;
using System;
using Items;
using GameFrame;

namespace Inventories
{
	public class Inventory : MonoBehaviour
	{
		public event Action OnItemsChanged;
		[SerializeField]
		private InventoryModel _inventoryModel;
		public InventoryModel Model => _inventoryModel;

		public int ItemsCnt => Model.HaveItems ? Model.Items.Length : 0;
		public int CellsCnt => Model.CellsCnt;

		public void GoItems(
			Action<Item, InventoryItemModel> clb
			)
		{
			if (_inventoryModel.Items == null)
				return;
			ItemsRepository itemsRepository = G.__().Repositories.Get<ItemsRepository>();
			foreach(InventoryItemModel inventoryItemModel in _inventoryModel.Items)
			{
				Item item = itemsRepository.Get(inventoryItemModel.ItemType);
				clb?.Invoke(item, inventoryItemModel);
			}
		}

		public void AddItem(
			InventoryItemModel inventoryItemModel
			)
		{
			_inventoryModel.AddItem(inventoryItemModel);
			OnItemsChanged?.Invoke();
		}

		public void RemoveItem(
			InventoryItemModel inventoryItemModel
			)
		{
			_inventoryModel.RemoveItem(inventoryItemModel);
			OnItemsChanged?.Invoke();
		}
	}
}
