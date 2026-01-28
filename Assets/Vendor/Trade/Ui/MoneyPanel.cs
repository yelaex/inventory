using UnityEngine;
using TMPro;

namespace Trade
{
	public class MoneyPanel : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text _moneyTxt;

		public void SetMoney(
			float money
			)
		{
			_moneyTxt.text = money.ToString();
		}
	}
}

