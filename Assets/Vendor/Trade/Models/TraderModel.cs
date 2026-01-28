using UnityEngine;
using System;

namespace Trade
{
	[Serializable]
	public class TraderModel
	{
		[SerializeField]
		private float _money;
		public float Money => _money;

		public void SetMoney(
			float money
			)
		{
			_money = money;
		}
	}
}

