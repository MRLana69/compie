using System.Collections;
using SYBO.Common;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway.Meta
{
	public class GameStateEventController : MonoBehaviour
	{
		[SerializeField]
		private EventChannel _playerStartedRun;

		[SerializeField]
		private EventChannel _wordHuntLetterPickedUp;

		[SerializeField]
		private EventChannel _characterLetterPickedUp;

		[SerializeField]
		private EventChannel _playerDiedEvent;

		[SerializeField]
		private EventChannel _reviveCancelledEvent;

		[SerializeField]
		private EventChannel _keyPickedUp;

		[SerializeField]
		private EventChannel _seasonTokenPickedUp;

		[SerializeField]
		private EventChannel _mysterBoxPickedUp;

		[SerializeField]
		private EventChannel _superMysterBoxPickedUp;

		[SerializeField]
		private CurrencyVariableMapping[] _currencyVariables;

		[SerializeField]
		private float _noReviveEndScreenDelay;

		[SerializeField]
		private float _reviveEndScreenDelay;

		private HoverboardSystem _hoverboardSystem;

		private ReviveSystem _reviveSystem;

		private RewardViewSystem _rewardViewSystem;

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		private void SubscribeToEvents()
		{
		}

		private void UnsubscribeFromEvents()
		{
		}

		private void HandleProfileLoaded(ProfileModel model)
		{
		}

		private void HandleProfileChanged(ProfileModel profile = null)
		{
		}

		private void HandleRunStarted()
		{
		}

		private void HandleKeyPickedUp()
		{
		}

		private void HandleMysteryBoxPickedUp()
		{
		}

		private void HandleSuperMysteryBoxPickedUp()
		{
		}

		private void HandleSeasonTokenPickedUp()
		{
		}

		private void HandleWordHuntLetterPickedUp()
		{
		}

		private void HandleCharacterHuntLetterPickedUp()
		{
		}

		private void RefreshAllCurrency()
		{
		}

		private void HandleCurrencyUpdated(Currency updatedCurrency, int delta, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private IntVariable GetCurrencyVariable(CurrencyType currencyType)
		{
			return null;
		}

		private void HandleOnMissionSetCompleted(MissionSetData missionSet)
		{
		}

		private void HandleSelectedBoardChanged(AvailableBoard board)
		{
		}

		private void HandlePlayerDied()
		{
		}

		private IEnumerator ShowMissionRewardDelayed(RewardItemData reward)
		{
			return null;
		}

		private IEnumerator ShowEndScreenDelayed()
		{
			return null;
		}

		private IEnumerator ShowReviveDelayed(RunReviveStateInfo stateInfo)
		{
			return null;
		}
	}
}
