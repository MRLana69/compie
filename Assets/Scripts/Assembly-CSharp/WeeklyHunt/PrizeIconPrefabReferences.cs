using System;
using UnityEngine;

namespace WeeklyHunt
{
	public class PrizeIconPrefabReferences : MonoBehaviour
	{
		[Serializable]
		private struct PrizeModel
		{
			public WeeklyHuntData.WeeklyHuntPrize rewardType;

			public GameObject iconPrefab;
		}

		[SerializeField]
		private PrizeModel[] modelReferences;

		public GameObject GetPrefab(WeeklyHuntData.PrizeData prizeData)
		{
			return null;
		}
	}
}
