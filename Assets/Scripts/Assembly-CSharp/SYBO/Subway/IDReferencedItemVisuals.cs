using UnityEngine;

namespace SYBO.Subway
{
	public class IDReferencedItemVisuals : ScriptableObject
	{
		[SerializeField]
		private string _id;

		[SerializeField]
		private ItemVisualSet _itemVisualSet;

		public string ID => null;

		public ItemVisualSet ItemVisualSet => null;

		public Sprite GetIcon()
		{
			return null;
		}

		public GameObject GetMenuModelPrefab()
		{
			return null;
		}
	}
}
