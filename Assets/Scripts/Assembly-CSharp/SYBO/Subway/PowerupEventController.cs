using SYBO.Common;
using SYBO.RunnerCore.Powers;
using SYBO.Subway.Meta;
using SYBO.Subway.State;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class PowerupEventController : MonoBehaviour
	{
		[SerializeField]
		private UpgradeSystem _upgradeSystem;

		[SerializeField]
		private EventChannel _gameEndedRunChannel;

		[SerializeField]
		private EventChannel _pogostickEventChannel;

		[SerializeField]
		private MainCharacterSystem _characterSystem;

		[SerializeField]
		private PogostickPickupConfig _config;

		[SerializeField]
		private CharacterDistanceDespawner _despawner;

		[SerializeField]
		private EventChannel _doubleTapEventChannel;

		[SerializeField]
		private EventChannel _activateHoverboardEventChannel;

		[SerializeField]
		private PowerConfig _randomBoardPowerConfig;

		[SerializeField]
		private EventChannel _magnetEventChannel;

		[SerializeField]
		private EventChannel _jetpackEventChannel;

		[SerializeField]
		private EventChannel _superSneakersEventChannel;

		[SerializeField]
		private EventChannel _doubleScoreEventChannel;

		[SerializeField]
		private EventChannel _debugDoubleJumpEventChannel;

		[SerializeField]
		private PowerConfig _doubleJumpPowerConfig;

		[SerializeField]
		private EventChannel _mysteryPowerupEventChannel;

		[SerializeField]
		private WeightedPowerConfig[] _mysteryPowerConfigs;

		[SerializeField]
		private EventChannelBool _mysteryPowerupSelected;

		[SerializeField]
		private bool _debug;

		private SyboRandomContainer _randomContainer;

		private HoverboardSystem _hoverboardSystem;

		private PowerSystem _powerSystem;

		private BoosterSystem _boosterSystem;

		private TutorialSystem _tutorialSystem;

		private LegacyEventLibrary _eventLibrary;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void HandleDoubleTap()
		{
		}

		private void SubscribeToChannel(EventChannel channel, UnityAction listener)
		{
		}

		private void UnsubscribeFromChannel(EventChannel channel, UnityAction listener)
		{
		}

		private void HandleMagnetPickedUp()
		{
		}

		private void HandleJetpackPickedUp()
		{
		}

		private void HandleSuperSneakersPickedUp()
		{
		}

		private void HandleDoubleScorePickedUp()
		{
		}

		private void HandleMysteryPowerupPickedUp()
		{
		}

		private void Cleanup()
		{
		}

		private void TryToActivateHoverboard()
		{
		}

		private void HandleActivateHoverboard()
		{
		}

		private void HandleDebugActivateDoubleJump()
		{
		}

		private void HandlePogostickPickedUp()
		{
		}
	}
}
