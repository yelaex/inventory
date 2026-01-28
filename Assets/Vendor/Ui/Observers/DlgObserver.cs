using Core;
using UnityEngine;

namespace Ui
{
	public class DlgObserver : ASingleton<DlgObserver>
	{
		private int _visibleCnt = 0;
		public bool IsAnyVisible
		{
			get
			{
				//Debug.Log($"_visibleCnt: {_visibleCnt}");
				return _visibleCnt > 0;
			}
		}

		public void OnShow()
		{
			//Debug.Log("OnShow");
			_visibleCnt++;
		}

		public void OnHide()
		{
			//Debug.Log("OnHide");
			_visibleCnt--;
		}
	}
}
