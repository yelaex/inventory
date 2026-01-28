using UnityEngine;
using Ui;
using Inventories;
using Trade;

namespace Characters
{
	public class Character : MonoBehaviour
    {
        [SerializeField]
        private CharacterModel _characterModel;
        public CharacterModel Model => _characterModel;

		private void OnMouseUp()
		{
			//Debug.Log($"{DlgObserver.__().IsAnyVisible}");
			if (DlgObserver.__().IsAnyVisible)
				return;
			InventoryDlg inventoryDlg = UiFactory.__().Get<InventoryDlg>();
			inventoryDlg.ShowForInventory(GetComponent<Inventory>());
		}
	}
}


