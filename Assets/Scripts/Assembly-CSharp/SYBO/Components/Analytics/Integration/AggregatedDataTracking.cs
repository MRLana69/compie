using System;
using System.Collections.Generic;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class AggregatedDataTracking : SingletonMonoBehaviour<AggregatedDataTracking>
	{
		[Serializable]
		public class DataContainer
		{
			public int KeysReceived;

			public int CoinsReceived;

			public int LastDayPlayed;

			public int UniqueDaysPlayed;

			public int SessionCount;

			public int MissingKeysCount;

			public int MissingCoinsCount;

			[SerializeField]
			private List<UnsampledPurchaseData> _unsampledPurchases;

			[SerializeField]
			private DataCompleteness _dataCompleteness;

			public List<UnsampledPurchaseData> UnsampledPurchases => null;

			public DataCompleteness DataCompleteness => DataCompleteness.Undefined;

			public DataContainer(DataCompleteness dataCompleteness, int initialKeysAmount = 0)
			{
			}

			public void AddUnsampledPurchase(string itemTitleId)
			{
			}

			public static string Serialize(DataContainer dataContainer)
			{
				return null;
			}

			public static DataContainer Deserialize(string dataString)
			{
				return null;
			}
		}

		[Serializable]
		public class UnsampledPurchaseData
		{
			public string ItemTitleId;

			public int Count;
		}

		public enum DataCompleteness
		{
			Undefined = 0,
			Full = 1,
			Partial = 2,
			None = 3
		}

		private const int MaxDaysInYear = 366;

		private bool _initialized;

		private bool _stoppedTracking;

		[SerializeField]
		private DataContainer _dataContainer;

		private int _currentKeysAmount;

		private int _currentCoinsAmount;

		private SessionTracker _sessionTracker;

		public void Initialize(bool hadUserInPlayerInfo, int sessionTimeoutSeconds)
		{
		}

		public void StopAggregatedDataTracking()
		{
		}

		private void OnApplicationFocus(bool focusStatus)
		{
		}

		private void Load(bool hadUserInPlayerInfo)
		{
		}

		private void Save()
		{
		}

		private void PlayerInfo_OnKeysChanged()
		{
		}

		private void PlayerInfo_OnCoinsChanged()
		{
		}

		private void CheckForNewUniqueDay()
		{
		}

		private int ConvertDateTimeToDay(DateTime dateTime)
		{
			return 0;
		}

		private void IncrementSession()
		{
		}

		private void UIScreenController_OnAwake()
		{
		}

		private void UIScreenController_OnPopupShown(string screenName)
		{
		}

		private void PurchaseHandler_OnIngameCurrencyPurchaseCompleted(object sender, PurchaseHandler.SyboInGameCurrencyPurchaseEventArgs e)
		{
		}
	}
}
