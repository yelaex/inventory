using UnityEngine;
using Ui;
using Inventories;

namespace Trade
{
	public class TradeDlg : Dlg
	{
		[SerializeField]
		public ItemsList _buyerList;
		[SerializeField]
		private ItemsList _sellerList;
		[SerializeField]
		private MoneyPanel _buyerMoneyPanel;
		[SerializeField]
		private MoneyPanel _sellerMoneyPanel;
		private Settings _settings;

		protected override void Start()
		{
			base.Start();
			OnHide += TradeDlg_OnHide; ;
		}

		private void TradeDlg_OnHide()
		{
			_settings.Buyer.OnItemsChanged -= Buyer_OnItemsChanged;
			_settings.Seller.OnItemsChanged -= Seller_OnItemsChanged;
		}

		public void ShowFor(
			Settings settings
			)
		{
			_settings = settings;

			_updateItemsLists();

			_settings.Buyer.OnItemsChanged += Buyer_OnItemsChanged;
			_settings.Seller.OnItemsChanged += Seller_OnItemsChanged;

			Show();
		}

		private void _updateItemsLists()
		{
			Trader buyerTrader = _settings.Buyer.GetComponent<Trader>();
			Trader sellerTrader = _settings.Seller.GetComponent<Trader>();

			_buyerList.ShowForInventory(new ItemsList.Settings()
			{
				Inventory = _settings.Buyer,
				ItemDlgContext = Items.ItemDlgContext.ForBuyer,
				Buyer = buyerTrader,
				Seller = sellerTrader,
			});
			_sellerList.ShowForInventory(new ItemsList.Settings()
			{
				Inventory = _settings.Seller,
				ItemDlgContext = Items.ItemDlgContext.ForSeller,
				Buyer = buyerTrader,
				Seller = sellerTrader,
			});

			_buyerMoneyPanel.SetMoney(buyerTrader.Model.Money);
			_sellerMoneyPanel.SetMoney(sellerTrader.Model.Money);
		}

		private void Seller_OnItemsChanged()
		{
			_updateItemsLists();
		}

		private void Buyer_OnItemsChanged()
		{
			_updateItemsLists();
		}

		public class Settings
		{
			public Inventory Buyer;
			public Inventory Seller;
		}
	}
}

