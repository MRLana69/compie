using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyVideoWidget : MonoBehaviour
	{
		[SerializeField]
		private AdsButtonWidget _adsButton;

		[SerializeField]
		private GameObject _adsButtonRoot;

		[SerializeField]
		private ModularRewardWidget _rewards;

		[SerializeField]
		private GameObject _claimableSpinEffect;

		[SerializeField]
		private GameObject _finalGlowEffect;

		[SerializeField]
		private GameObject _claimedCheckmark;

		[SerializeField]
		private GameObject _currentRewardFrame;

		[SerializeField]
		private GameObject _claimedContainer;

		[SerializeField]
		private GameObject _finalMessageText;

		[SerializeField]
		private GameObject _stepNextUnclaimed;

		[SerializeField]
		private GameObject _stepNextUnclaimedNotFinal;

		private int _index;

		private Action<int> _videoWatchedAction;

		public void Initialize(RewardItemData reward, int videoIndex, int fixedCount, int totalVideosWatched, Action<int> videoWatchedAction)
		{
		}

		private void OnAdWatched()
		{
		}

		public void ShowWatchButton()
		{
		}
	}
}
