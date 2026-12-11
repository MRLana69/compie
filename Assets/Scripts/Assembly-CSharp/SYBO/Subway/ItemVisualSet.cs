using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class ItemVisualSet : IItemVisualSet
	{
		[SerializeField]
		private Sprite _icon;

		[SerializeField]
		private GameObject _menuModel;

		public Sprite Icon => null;

		public GameObject MenuModel => null;
	}
}
