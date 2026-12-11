using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using SYBO.Subway.Pickups;

public class GameStats
{
	private const int SCORE_FOR_PICKUPS = 30;

	private const int AMOUNT_BY_WHICH_EXTRA_SCORE_IS_CONSUMED = 4;

	private const float HOVERBOARD_COOLDOWN = 5f;

	public bool BragNotifyDone;

	public bool BragFacebookDone;

	private int _coinsSpawned;

	private int _coinsSpawnedRun;

	private int _coinsCollectedRaw;

	private int _coinsCollectedRawRun;

	private int _xoredNumberOfCoinsCollected;

	private int _xoredNumberOfCoinsRun;

	private int _coinMultiplier;

	private int _coinsWithJetpack;

	private int _coinsWithPogoStick;

	private int _coinsInAir;

	private int _coinCollectedOnLeftTrack;

	private int _coinsCollectedOnCenterTrack;

	private int _coinsCollectedOnRightTrack;

	private int _coinsWithCoinMagnetCount;

	private bool _scoreBoosterActivated;

	private int _scoreBoosterTier;

	private int _scoreBoosterTierRun;

	private bool _characterDayEventActivated;

	private int _score;

	private float _metersLastUsedForScore;

	private float _meterScore;

	private int _amountLeftToConsume;

	private bool _isPausedPowerups;

	private Dictionary<int, int> _spawnedPickupsLastRun;

	private Dictionary<int, int> _powerupActivationCountsLastRun;

	private Dictionary<int, int> _mysteryPowerupActivationCountsLastRun;

	private List<ActivePowerup> _listOfActivePowerups;

	private Dictionary<UpgradeType, bool> _missionEachPowerupPickupStatus;

	private float _metersInCurrentGame;

	private int _stumbles;

	private int _stumblesRun;

	private int _jumps;

	private int _jumpsOverTrainsCount;

	private int _rollCount;

	private int _rollsLeftTrackCount;

	private int _rollsCenterTrackCount;

	private int _rollsRightTrackCount;

	private int _dodgeBarrierCount;

	private int _jumpBarrierCount;

	private int _jumpHighBarrierCount;

	private int _trainHitCount;

	private int _movingTrainHit;

	private int _barrierHitCount;

	private int _jetpackPickupsCollected;

	private int _jetpackPickupsCollectedRun;

	private int _superSneakerPickupsCollected;

	private int _superSneakerPickupsCollectedRun;

	private int _pogoStickPickupsCollected;

	private int _pogoStickPickupsCollectedRun;

	private int _dailyLetterPickupsCollected;

	private int _dailyLetterPickupsCollectedRun;

	private int _characterLetterPickupsCollected;

	private int _characterLetterPickupsCollectedRun;

	private int _coinMagnetPickupsCollected;

	private int _coinMagnetPickupsCollectedRun;

	private int _mysteryBoxPickupsCollected;

	private int _mysteryBoxPickupsCollectedRun;

	private int _superMysteryBoxPickupsCollected;

	private int _superMysteryBoxPickupsCollectedRun;

	private int _doubleMultiplierPickupsCollected;

	private int _doubleMultiplierPickupsCollectedRun;

	private int _huntTokensCollected;

	private int _huntTokensCollectedRun;

	private int _pickedUpPowerups;

	private int _keyPickupsCollected;

	private int _keyPickupsCollectedRun;

	private static GameStats instance;

	[CompilerGenerated]
	private Action m_OnCoinsChanged;

	[CompilerGenerated]
	private Action<int> m_OnCoinsIncreased;

	[CompilerGenerated]
	private Action m_OnScoreChanged;

	[CompilerGenerated]
	private Action m_OnJumpsChanged;

	[CompilerGenerated]
	private Action m_OnRollsChanged;

	[CompilerGenerated]
	private Action<UpgradeType> m_PowerupTriggered;

	[CompilerGenerated]
	private Action m_OnMysteryBoxPickup;

	[CompilerGenerated]
	private Action m_OnSuperMysteryBoxPickup;

	public int CoinsSpawned => 0;

	public int CoinsSpawnedRun => 0;

	public int CoinsCollectedRaw => 0;

	public int CoinsCollectedRawRun => 0;

	public int CoinsCollected
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int CoinsCollectedRun
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int CoinMultiplier => 0;

	public int CoinsWithJetpack => 0;

	public bool ScoreBoosterActivated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int ScoreBoosterTier
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int ScoreBoosterTierRun => 0;

	public bool CharacterDayEventActivated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsPausedPowerups
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int Score => 0;

	public Dictionary<UpgradeType, bool> MissionEachPowerupPickupStatus => null;

	public float MetersInCurrentGame
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int Stumbles => 0;

	public int StumblesRun => 0;

	public int JumpsOverTrainsCount => 0;

	public int RollCount
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int JumpHighBarrierCount => 0;

	public int MovingTrainHitCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int JetpackPickupsCollected
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int JetpackPickupsCollectedRun => 0;

	public int SuperSneakerPickupsCollected
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int SuperSneakerPickupsCollectedRun => 0;

	public int PogoStickPickupsCollected
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int PogoStickPickupsCollectedRun => 0;

	public int DailyLetterPickupsCollected => 0;

	public int DailyLetterPickupsCollectedRun => 0;

	public int CharacterLetterPickupsCollected => 0;

	public int CharacterLetterPickupsCollectedRun => 0;

	public int CoinMagnetPickupsCollected
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int CoinMagnetPickupsCollectedRun => 0;

	public int MysteryBoxPickupsCollected => 0;

	public int MysteryBoxPickupsCollectedRun => 0;

	public int SuperMysteryBoxPickupsCollected => 0;

	public int SuperMysteryBoxPickupsCollectedRun => 0;

	public int DoubleMultiplierPickupsCollected
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int DoubleMultiplierPickupsCollectedRun => 0;

	public int HuntTokensCollected => 0;

	public int HuntTokensCollectedRun => 0;

	public int KeyPickupsCollected => 0;

	public int KeyPickupsCollectedRun => 0;

	public static GameStats Instance => null;

	public event Action OnCoinsChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<int> OnCoinsIncreased
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnScoreChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnJumpsChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnRollsChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<UpgradeType> PowerupTriggered
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnMysteryBoxPickup
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnSuperMysteryBoxPickup
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private GameStats()
	{
	}

	public void CoinsSpawnedIncrement()
	{
	}

	public void CoinsCollectedRawIncrement()
	{
	}

	public void CoinsCollectedIncrement(int count)
	{
	}

	public void CoinsWithJetpackIncrement()
	{
	}

	public void CoinsWithPogoStickIncrement()
	{
	}

	public void CoinsInAirIncrement()
	{
	}

	public void CoinsCollectedOnLeftTrackIncrement()
	{
	}

	public void CoinsCollectedOnCenterTrackIncrement()
	{
	}

	public void CoinsCollectedOnRightTrackIncrement()
	{
	}

	public void CoinMagnetCountIncrement()
	{
	}

	public void ScoreBoosterTierIncrement()
	{
	}

	public void CalculateScore()
	{
	}

	public void ResetAmountNeededToAdjustScoreBy()
	{
	}

	public void IncreaseAmountNeededToAdjustScoreBy(int amount)
	{
	}

	private int ConsumeAmountNeededToAdjustScoreBy(int amount)
	{
		return 0;
	}

	public void AddScoreForPickup(UpgradeType type)
	{
	}

	private void AddScoreForPickup(bool wasPowerup)
	{
	}

	private void ResetScore()
	{
	}

	public void ResetGame()
	{
	}

	public void ResetRun()
	{
	}

	private void PickupManager_OnPickupSpawned(object sender, PickupManager.PickupEventArgs args)
	{
	}

	public int GetPickupCountSpawnedLastRun(PickupType pickup)
	{
		return 0;
	}

	public ActivePowerup TriggerPowerup(UpgradeType type, bool triggeredViaMysteryPowerup = false)
	{
		return null;
	}

	public int GetPowerupActivationCountLastRun(UpgradeType upgrade)
	{
		return 0;
	}

	public int GetMysteryPowerupActivationCountLastRun(UpgradeType upgrade)
	{
		return 0;
	}

	public List<ActivePowerup> GetActivePowerups()
	{
		return null;
	}

	public bool IsPowerupActive(UpgradeType type)
	{
		return false;
	}

	public void UpdatePowerupTimes(float deltaTime)
	{
	}

	public void ClearPowerups()
	{
	}

	public void RemoveHoverBoardPowerup()
	{
	}

	public void StumbleCountIncrement()
	{
	}

	public void JumpCountIncrement()
	{
	}

	public void JumpsOverTrainsCountIncrement()
	{
	}

	public void RollCountIncrement()
	{
	}

	public void RollsLeftTrackCountIncrement()
	{
	}

	public void RollsCenterTrackCountIncrement()
	{
	}

	public void RollsRightTrackCountIncrement()
	{
	}

	public void DodgeBarrierCountIncrement()
	{
	}

	public void JumpBarrierCountIncrement()
	{
	}

	public void JumpHighBarrierCountIncrement()
	{
	}

	public void TrainHitCountIncrement()
	{
	}

	public void BarrierHitCountIncrement()
	{
	}

	public void JetpackPickupsCollectedIncrement()
	{
	}

	public void SuperSneakerPickupsCollectedIncrement()
	{
	}

	public void PogoStickPickupsCollectedIncrement()
	{
	}

	public void DailyLetterPickupsCollectedIncrement()
	{
	}

	public void CharacterLetterPickupsCollectedIncrement()
	{
	}

	public void CoinMagnetPickupsCollectedIncrement()
	{
	}

	public void MysteryBoxPickupsCollectedInrement()
	{
	}

	public void SuperMysteryBoxPickupsCollectedIncrement()
	{
	}

	public void DoubleMultiplierPickupsCollectedIncrement()
	{
	}

	public void HuntTokensCollectedIncrement()
	{
	}

	private void ReportOneOfEachPowerupIfApplicable(UpgradeType upgradeType)
	{
	}

	public void PickedUpPowerupsIncrement()
	{
	}

	public void KeyPickupsCollectedIncrement()
	{
	}

	public void RunCompleted()
	{
	}

	public static int CoinToScoreConversion(int coins)
	{
		return 0;
	}
}
