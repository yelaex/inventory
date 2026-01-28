using UnityEngine;
using UnityEngine.UI;
using Ui;
using GameFrame;
using Inventories;

namespace Trade
{
	public class TradeBtn : MonoBehaviour
	{
		[SerializeField]
		private Inventory _seller;
		[SerializeField]
		private Inventory _buyer;

		private void Start()
		{
			GetComponent<Button>().onClick.AddListener(() => {
				UiFactory.__().Get<TradeDlg>().ShowFor(new TradeDlg.Settings()
				{
					Buyer = _buyer,
					Seller = _seller,
				});
			});
		}
	}
}

