using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class EndRunCoinWidget : MonoBehaviour
	{
		[SerializeField]
		private EndRunSequence _endRunSequence;

		[SerializeField]
		private DoubleCoinsAdWatchingControl _doubleCoinsAdControl;

		[SerializeField]
		private EndRunCoinDoubler _coinDoubler;

		private bool OwnsCoinDoubler => false;

		private bool HasGivenBonusCoins => false;

		public void SequenceStarted()
		{
		}

		public void SequenceEnded()
		{
		}

		private void ShowBonusCoins()
		{
		}

		private void HandleOnDoubleCoinsAdWatchedSuccess(RewardItemData reward)
		{
		}

		private void ShowCoinDoubler()
		{
		}
	}
}
