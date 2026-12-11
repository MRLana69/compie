using System;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class CoinContainer : MonoBehaviour
	{
		private const float SPECIAL_SALE_ELEMENTS_OFFSET = -150f;

		private const float DEFAULT_OFFSET_FOR_ELEMENTS_ON_DISPLAY_VALUE = -59.5f;

		[NonSerialized]
		public float offsetForElementsOnDisplay;

		[SerializeField]
		private UITable _table;

		public int counterForElementsOnDisplay { get; set; }

		public void Reset()
		{
		}

		public void ActivateSpecialSale()
		{
		}

		public void UseDefaultOffsetForElementsOnDisplay()
		{
		}

		public void RepositionTable()
		{
		}

		public void RepositionTableNow()
		{
		}

		public GameObject AddChildPrefab(GameObject prefab)
		{
			return null;
		}

		public GameObject AddChildGo(GameObject go)
		{
			return null;
		}
	}
}
