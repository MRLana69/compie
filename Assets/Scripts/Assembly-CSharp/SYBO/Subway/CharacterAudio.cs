using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterAudio : AudioHandler
	{
		[SerializeField]
		private CharacterStumble _characterStumble;

		[SerializeField]
		private CharacterMotor _characterMotor;

		[SerializeField]
		private CharacterMotorEvents _characterEvents;

		[SerializeField]
		private CharacterGraphicsController _characterGraphicsController;

		[SerializeField]
		private AudioClipInfo _dodgeLeft;

		[SerializeField]
		private AudioClipInfo _dodgeRight;

		[SerializeField]
		private AudioClipInfo _hoverboardDodgeLeft;

		[SerializeField]
		private AudioClipInfo _hoverboardDodgeRight;

		[SerializeField]
		private AudioClipInfo _teleboardDodgeLeft;

		[SerializeField]
		private AudioClipInfo _teleboardDodgeRight;

		[SerializeField]
		private AudioClipInfo _stumbleSound;

		[SerializeField]
		private AudioClipInfo _stumbleBushSound;

		[SerializeField]
		private AudioClipInfo _stumbleSideSound;

		[SerializeField]
		private AudioClipInfo _powerupSound;

		[SerializeField]
		private AudioClipInfo _powerdownSound;

		[SerializeField]
		private AudioClipInfo _coinSound;

		[SerializeField]
		private AudioClipInfo _pickupSound;

		[SerializeField]
		private AudioClipInfo _jetpackLoop;

		[SerializeField]
		private AudioClipInfo _magnetLoop;

		[SerializeField]
		private AudioClipInfo[] _headstartSound;

		[SerializeField]
		private AudioClipInfo[] _scoreBoosterSound;

		[SerializeField]
		private AudioClipInfo _reviveSfx;

		[SerializeField]
		private EventChannel _characterAutoRevived;

		[SerializeField]
		private EventChannel _playerRevived;

		[SerializeField]
		private EventChannelBool _coinAudioSelected;

		[SerializeField]
		private EventChannel _jetpackStart;

		[SerializeField]
		private EventChannel _jetpackEnd;

		[SerializeField]
		private EventChannel _magnetStart;

		[SerializeField]
		private EventChannel _magnetEnd;

		[SerializeField]
		private EventChannel _doubleScorePickedUp;

		[SerializeField]
		private EventChannel _magnetPickedUp;

		[SerializeField]
		private EventChannel _pogoStickPickedUp;

		[SerializeField]
		private EventChannel _sneakersPickedUp;

		[SerializeField]
		private EventChannel _letterPickedUp;

		[SerializeField]
		private EventChannel _mysteryBoxPickedUp;

		[SerializeField]
		private EventChannel _superMysteryBoxPickedUp;

		[SerializeField]
		private EventChannel _seasonTokenPickedUp;

		[SerializeField]
		private EventChannel _keyPickedUp;

		[SerializeField]
		private EventChannel _characterLetterPickedUp;

		[SerializeField]
		private EventChannel _mysteryPowerupPickedUp;

		[SerializeField]
		private EventChannel _powerupExpired;

		[SerializeField]
		private EventChannel _hoverboardEnabled;

		[SerializeField]
		private EventChannel _hoverboardExpired;

		[SerializeField]
		private EventChannel _headstartEngaged;

		[SerializeField]
		private EventChannel _headstartIncreased;

		[SerializeField]
		private EventChannel _headstartEnded;

		[SerializeField]
		private EventChannel _scoreBoosterAdded;

		[SerializeField]
		private AnimationEventAudioMapping[] _animationSounds;

		[SerializeField]
		private ActivePowerups _activePowerups;

		[SerializeField]
		private BoolVariable _muteSprayCan;

		[SerializeField]
		private AnimationCurve _jetpackPitchCurve;

		private AudioClipInfo[] _stumbleClips;

		private AudioSource _jetpackSource;

		private AudioSource _magnetSource;

		private AudioSource _reviveSource;

		private int[] _pentatonicScale;

		private int _scaleSequence;

		private int _flySequence;

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void HandleOnChangeTrack(int direction)
		{
		}

		private bool IsUsingTeleboard()
		{
			return false;
		}

		private void PlayLaneChangeAudio(int direction, AudioClipInfo leftClip, AudioClipInfo rightClip)
		{
		}

		private void HandleOnStumble(DeathCause cause)
		{
		}

		private void HandleOnKill(DeathCause cause)
		{
		}

		private void OnJetpackStart()
		{
		}

		private void OnJetpackStop()
		{
		}

		private void OnMagnetStart()
		{
		}

		private void OnMagnetStop()
		{
		}

		private void OnCharacterAutoRevived()
		{
		}

		private void OnPlayerRevived()
		{
		}

		private void OnCoinPickedUp(bool isInAir)
		{
		}

		private void OnNonCoinPickupPickedUp()
		{
		}

		private void OnPowerupExpired()
		{
		}

		private void OnHeadstartEngagedOrIncreased()
		{
		}

		private void OnHeadstartEnded()
		{
		}

		private void OnScoreBoosterAdded()
		{
		}

		private void HandleAnimationEventTriggered(CharacterAnimationEventType obj)
		{
		}

		private void OnDisable()
		{
		}
	}
}
