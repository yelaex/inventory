using UnityEngine;
using UnityEngine.UI;
using System;

namespace Ui
{
	public class Dlg : MonoBehaviour
	{
		[SerializeField]
		public Button _closeBtn;

		public event Action OnShow;
		public event Action OnHide;

		private bool _isVisible = false;
		public bool IsVisible => _isVisible;

		virtual protected void Start()
		{
			if(!_isVisible && gameObject.activeSelf)
			{
				Hide();
			}
			if(_closeBtn != null)
			{
				_closeBtn.onClick.AddListener(Hide);
			}
		}

		public void Show()
		{
			gameObject.SetActive(true);
			_isVisible = true;
			OnShow?.Invoke();
			DlgObserver.__().OnShow();
		}

		public void Hide()
		{
			gameObject.SetActive(false);
			_isVisible = false;
			OnHide?.Invoke();
			DlgObserver.__().OnHide();
		}
	}
}
