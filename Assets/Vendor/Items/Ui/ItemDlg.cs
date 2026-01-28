using Ui;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Inventories;
using Trade;

namespace Items
{
	public class ItemDlg : Dlg
	{
		[SerializeField]
		private Image _iconImg;
		[SerializeField]
		private TMP_Text _itemCategoryTxt;
		[SerializeField]
		private TMP_Text _itemLabelTxt;
		[SerializeField]
		private TMP_Text _itemPriceTxt;

		[SerializeField]
		private Button _sellBtn;
		[SerializeField]
		private Button _buyBtn;

		private Item _item;
		private Settings _settings;

		override protected void Start()
		{
			base.Start();
			_initBtns();
		}

		public void ShowFor(
			Settings settings
			)
		{
			_settings = settings;
			_item = settings.Item;

			_iconImg.sprite = _item.Icon;

			_itemCategoryTxt.text = _item.Model.ItemCategory.ToString();
			_itemLabelTxt.text = _item.Model.Label;
			_itemPriceTxt.text = _item.Model.Price.ToString();

			_adaptBtns(settings.ItemDlgContext);

			Show();
		}

		private void _adaptBtns(ItemDlgContext itemDlgContext)
		{
			_sellBtn.gameObject.SetActive(itemDlgContext == ItemDlgContext.ForBuyer);
			_buyBtn.gameObject.SetActive(itemDlgContext == ItemDlgContext.ForSeller);
		}

		private void _initBtns()
		{
			_sellBtn.onClick.AddListener(() =>
			{
				Debug.Log($"_sellBtn: {_settings.Buyer.transform}");
				if (_settings.Seller.Buy(_settings.InventoryItemModel))
				{
					_settings.Buyer.Sell(_settings.InventoryItemModel);
					Hide();
				}
			});
			_buyBtn.onClick.AddListener(() => {
				Debug.Log($"_buyBtn: {_settings.Buyer.transform}");
				if (_settings.Buyer.Buy(_settings.InventoryItemModel))
				{
					_settings.Seller.Sell(_settings.InventoryItemModel);
					Hide();
				}
			});
		}

		public class Settings
		{
			public Item Item;
			public InventoryItemModel InventoryItemModel;
			public ItemDlgContext ItemDlgContext;
			public Trader Buyer;
			public Trader Seller;
		}
	}
}
