using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta.CoreRunner;
using UnityEngine;

namespace SYBO.Subway
{
	public class PlayerScoreController : MonoBehaviour
	{
		private const float HeadStartAwardDuration = 5f;

		[SerializeField]
		private int _pointsPerPickup;

		[SerializeField]
		private int _pointsPerCoin;

		[SerializeField]
		private float _pointsPerDistance;

		[SerializeField]
		private int[] _headstartTierPoints;

		[SerializeField]
		private EventChannel _playerPausedRun;

		[SerializeField]
		private EventChannel _gameCountdownStarted;

		[SerializeField]
		private EventChannel _runStarted;

		[SerializeField]
		private EventChannel _playerQuitRun;

		[SerializeField]
		private EventChannel _playerRevived;

		[SerializeField]
		private EventChannelInt _coinsCollected;

		[SerializeField]
		private List<EventChannel> _pickupEvents;

		private RunSessionData _runSessionData;

		[SerializeField]
		private ActivePowerups _activePowerups;

		private readonly SmoothInt _headStartPoints;

		private float _lastDistanceAdded;

		private bool _onRunLocalPause;

		private CoreRunnerManager _runnerManager;

		private ScoreMultiplierManager _scoreMultiplier;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnRunPaused()
		{
		}

		private void OnRunUnpaused()
		{
		}

		private void HandleRunStarted()
		{
		}

		private void HandleOnPlayerQuitRun()
		{
		}

		private void Update()
		{
		}

		private void HandleHeadStartTierChanged(int tier)
		{
		}

		private void HandleCoinsCollected(int coins)
		{
		}

		private void HandlePickupPickedUp()
		{
		}

		private void AddScore(float points)
		{
		}

		private void HandlePlayerRevived()
		{
		}

		private void Reset()
		{
		}
	}
}
