using System;
using UnityEngine;

namespace Info
{
	[Serializable]
	public class Outfit
	{
		public Color32 buttonBgColor;

		public Color32 buttonIconColor;

		public PurchaseData.UnlockType unlockType;

		public int uiPriority;

		public bool isNewInThisUpdate;

		public int price;

		public string title;

		public Outfit Clone()
		{
			return null;
		}

		public void Copy(Outfit copyFrom)
		{
		}
	}
}
