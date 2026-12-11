using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class FlyingSpriteIdentifierAndDestination
	{
		public RewardType RewardType;

		public string RewardID;

		public CurrencyCounter CurrencyCounter;

		public Transform Root;

		public bool Matches(RewardItemData reward)
		{
			return false;
		}
	}
}
