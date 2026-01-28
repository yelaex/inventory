using Core;
using UnityEngine;

namespace Items
{
	[CreateAssetMenu(fileName = "ItemsRepository", menuName = "Game Frame/Repositories/ItemsRepository", order = 51)]
	public class ItemsRepository : ScriptableRepository<ItemType, Item>
	{
		protected override bool IsEqual(ItemType type, Item checkElement)
		{
			return checkElement.Model.ItemType == type;
		}
	}
}
