using System;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace UI.DoubleCoinsVideo
{
	public abstract class DoubleCoinsVideo : MonoBehaviour
	{
		public static Action<CelebrationReward> onDoubleCoinsReceived;

		protected DoubleCoinsVideoPayload _payload;

		private int _amount;

		private const string DOUBLE_COINS_VIDEO_PAYOUT_CAP_KEY = "DoubleCoinsVideoPayoutCap";

		private const int DEFAULT_CAP = 3000;

		public static int payoutCap => 0;

		public abstract void Setup(DoubleCoinsVideoPayload payload);

		public virtual void SetCoinVisualValue(int coinValue)
		{
		}

		protected void WatchVideo()
		{
		}
	}
}
