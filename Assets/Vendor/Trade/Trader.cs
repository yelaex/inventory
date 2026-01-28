using Inventories;
using Items;
using UnityEngine;
using System;
using GameFrame;

namespace Trade
{
	public class Trader : MonoBehaviour
	{
		public event Action<float> OnAddMoney;
		public event Action<float> OnSubMoney;
		public event Action<float> OnSetMoney;
		[SerializeField]
		private TraderModel _traderModel;
		public TraderModel Model => _traderModel;

		public bool Buy(
			InventoryItemModel inventoryItemModel
			)
		{
			Item item = G.__().Repositories.Get<ItemsRepository>().Get(inventoryItemModel.ItemType);
			if(item.Model.Price > Model.Money)
			{
				return false;
			}
			Inventory inventory = GetComponent<Inventory>();
			SubMoney(item.Model.Price);
			inventory.AddItem(inventoryItemModel);

			return true;
		}

		public void Sell(
			InventoryItemModel inventoryItemModel
			)
		{
			Item item = G.__().Repositories.Get<ItemsRepository>().Get(inventoryItemModel.ItemType);
			Inventory inventory = GetComponent<Inventory>();
			AddMoney(item.Model.Price);
			inventory.RemoveItem(inventoryItemModel);
		}

		public void AddMoney(float money)
		{
			_setMoney(Model.Money + money);
			OnAddMoney?.Invoke(money);
		}

		public void SubMoney(float money)
		{
			_setMoney(Model.Money - money);
			OnSubMoney?.Invoke(money);
		}

		private void _setMoney(float money)
		{
			Model.SetMoney(money);
			OnSetMoney?.Invoke(money);
		}
	}
}

