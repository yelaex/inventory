using UnityEngine;
using Items;
using UnityEngine.UI;
using Ui;

namespace Inventories
{
	public class Cell : MonoBehaviour
	{
		[SerializeField]
		private Image iconImg;
		private Item _item;

		public void Setup(
			ItemDlg.Settings settings
			)
		{
			if(settings.Item == null)
			{
				iconImg.gameObject.SetActive(false);
				return;
			}
			_item = settings.Item;
			// Fill all info here
			iconImg.sprite = _item.Icon;

			GetComponent<Button>().onClick.AddListener(() =>
			{
				UiFactory.__().Get<ItemDlg>(new UiFactory.Settings()
				{
					ShowOnTop = true,
				}).ShowFor(settings);
			});
		}
	}
}
