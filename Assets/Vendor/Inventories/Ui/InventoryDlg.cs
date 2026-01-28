using Trade;
using Ui;
using UnityEngine;

namespace Inventories
{
	public class InventoryDlg : Dlg
	{
		[SerializeField]
		private ItemsList _itemsList;
		[SerializeField]
		private MoneyPanel _moneyPanel;

		public void ShowForInventory(
			Inventory inventory
			)
		{
			_itemsList.ShowForInventory(new ItemsList.Settings()
			{
				Inventory = inventory,
			});
			_moneyPanel.SetMoney(inventory.GetComponent<Trader>().Model.Money);
			Show();
		}
	}
}
