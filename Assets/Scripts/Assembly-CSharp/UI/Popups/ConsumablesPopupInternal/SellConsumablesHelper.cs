using System;
using System.Collections.Generic;
using InApp;
using Info;
using Kiloo.Common.Ads;
using UnityEngine;

namespace UI.Popups.ConsumablesPopupInternal
{
	public class SellConsumablesHelper
	{
		private int _purchaseCount;

		private bool _purchaseInProgress;

		private readonly UIScreenController _screenController;

		private static Dictionary<UpgradeType, int> _defaultVideoRewardAmounts;

		private static Dictionary<UpgradeType, string> _videoRewardAmountOSKeys;

		public static Action<InAppItemModel.ItemType, int> OnRewardWithVideo;

		public static Dictionary<UpgradeType, int> defaultVideoRewardAmounts => null;

		public static Dictionary<UpgradeType, string> videoRewardAmountOSKeys => null;

		private SellableConsumable activeConsumable => null;

		public void DidShowConsumablesPopup()
		{
		}

		public void DidHideConsumablesPopup()
		{
		}

		public void MakePurchase(bool isInRun, Action OnPurchaseSuccessful = null, Action OnPurchaseFailed = null)
		{
		}

		public bool IsConsumableVideoCached(bool isInRun)
		{
			return false;
		}

		public bool IsConsumableVideoLocationAvailable(bool isInRun)
		{
			return false;
		}

		private string GetVideoIdForConsumable(bool isInRun)
		{
			return null;
		}

		public AdLocationInfo GetAdLocationInfo(bool isInRun)
		{
			return null;
		}

		public int GetConsumableRewardForVideo(bool isInRun)
		{
			return 0;
		}

		public SellableConsumable GetConsumableReward(bool isInRun)
		{
			return null;
		}

		public UpgradeType GetConsumableUpgradeType(bool isInRun)
		{
			return UpgradeType._notset;
		}

		public void ShowVideoForConsumable(bool isInRun, Action onVideoFinished)
		{
		}

		private void LogPurchases()
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
