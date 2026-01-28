using UnityEngine;
using Ui;
using Core;
using GameFrame;
using Items;
using Trade;
using static UnityEditor.Progress;

namespace Inventories
{
	public class ItemsList : MonoBehaviour
	{
		[SerializeField]
		private Transform _itemsList;
		private Settings _settings;

		public void ShowForInventory(
			Settings settings
			)
		{
			_settings = settings;
			_itemsList.Clear();
			Cell cellOrigin = (Cell)G.__().Repositories.Get<UiRepository>().Get<Cell>();
			UiFactory uiFactory = UiFactory.__();

			settings.Inventory.GoItems((item, InventoryItemModel) => {
				Cell newCell = uiFactory.Instantiate<Cell>(new UiFactory.Settings()
				{
					Parent = _itemsList,
				});
				newCell.Setup(new Items.ItemDlg.Settings()
				{
					Item = item,
					ItemDlgContext = settings.ItemDlgContext,
					InventoryItemModel = InventoryItemModel,

					Buyer = settings.Buyer,
					Seller = settings.Seller,
				});
			});
			int emptyCellsCnt = settings.Inventory.CellsCnt - settings.Inventory.ItemsCnt;
			if(emptyCellsCnt > 0)
			{
				for(int i = 0; i < emptyCellsCnt; i++)
				{
					Cell newCell = uiFactory.Instantiate<Cell>(new UiFactory.Settings()
					{
						Parent = _itemsList,
					});
					newCell.Setup(new Items.ItemDlg.Settings()
					{
						// Empty cell
					});
				}
			}
		}

		public class Settings
		{
			public Inventory Inventory;
			public ItemDlgContext ItemDlgContext;
			public Trader Buyer;
			public Trader Seller;
		}
	}
}
