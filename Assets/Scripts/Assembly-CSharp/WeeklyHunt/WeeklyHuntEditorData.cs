using System;
using System.Collections.Generic;
using UnityEngine;

namespace WeeklyHunt
{
	public class WeeklyHuntEditorData : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public class PeriodData
		{
			public bool twoWeekPeriod;

			public int itemsToCollect;

			[NonSerialized]
			public int itemsCollected;

			public bool hiddenUntilUnlocked;

			public string periodTitleSuffix;

			public DateTime periodStartDate;

			public DateTime periodEndDate;

			public long serializedPeriodStartDate;

			public long serializedPeriodEndDate;

			public WeeklyHuntData.PrizeData mainPrize;

			public WeeklyHuntData.PrizeData alternatePrize;

			public bool hasAlternatePrize;

			public string GetPeriodTitle()
			{
				return null;
			}
		}

		private static WeeklyHuntEditorData _instance;

		public PeriodData[] periodData;

		public static WeeklyHuntEditorData Instance => null;

		public Dictionary<int, WeeklyHuntData.WeeklyHuntPeriodData> GetPeriodData()
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
