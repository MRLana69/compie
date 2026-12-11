using System;
using DG.Tweening;
using SYBO.Subway.State;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class EndRunSequence : MonoBehaviour
	{
		public Action OnSequenceDone;

		[SerializeField]
		private EndRunCoinWidget _endRunCoinWidget;

		[SerializeField]
		private SeasonHuntProgressWidget _seasonHuntProgress;

		[SerializeField]
		private ChallengeProgressWidget _challengeProgress;

		[SerializeField]
		private TMP_Text _scoreValueText;

		[SerializeField]
		private TMP_Text _multiplierText;

		[SerializeField]
		private Animator _multiplierAnimator;

		[SerializeField]
		private bool _splitScoreFromCoinScore;

		[SerializeField]
		private TMP_Text _coinValueText;

		[SerializeField]
		private Color _coinsColorAfterDoubling;

		[SerializeField]
		private float _initialDelay;

		[SerializeField]
		private float _multiplierPopDelay;

		[SerializeField]
		private float _pauseBetweenCount;

		[SerializeField]
		private float _scoreCountTimePerThousand;

		[SerializeField]
		private float _minScoreCountTime;

		[SerializeField]
		private float _scoreCountTimeCap;

		[SerializeField]
		private float _coinCountTimePerHundred;

		[SerializeField]
		private float _keysCountTimePerHundred;

		[SerializeField]
		private float _minCoinCountTime;

		[SerializeField]
		private float _minKeysCounttime;

		[SerializeField]
		private float _coinCountTimeCap;

		[SerializeField]
		private float _keysCountTimeCap;

		[SerializeField]
		private float _bonusCoinDelay;

		[SerializeField]
		private float _colorChangeTime;

		private Sequence _endRunSequence;

		private BaseProgressWidget _progressWidget;

		private LegacyEventLibrary _eventLibrary;

		private int _currentScore;

		private int _currentCoins;

		private int _currentKeys;

		private float _totalScoreCountDuration;

		private RunSessionData RunSessionData => null;

		private bool OwnsCoinDoubler => false;

		private bool HasGivenBonusCoins => false;

		private int Score => 0;

		private int ScoreWithCoins => 0;

		private int CoinsPickedUp => 0;

		private int KeysPickedUp => 0;

		private int CoinsWithBonus => 0;

		private int EndGameCoins => 0;

		private void Awake()
		{
		}

		public void Init()
		{
		}

		public void StartSequence()
		{
		}

		public void ShowBonusCoins()
		{
		}

		public void SkipToEnd()
		{
		}

		public void KillSequence()
		{
		}

		private void SetupProgressWidget()
		{
		}

		private void PopMultiplier()
		{
		}

		private Sequence CreateCoinTween(int targetCoins, float forcedDuration = -1f)
		{
			return null;
		}

		private Sequence CreateKeysTween(int targetKeys, float forcedDuration = -1f)
		{
			return null;
		}

		private Tween CreateScoreTween(int targetScore, float forcedDuration = -1f)
		{
			return null;
		}

		private Sequence CreateSyncedCoinScoreTween(int targetCoins, int targetScore)
		{
			return null;
		}

		private void UpdateScore()
		{
		}

		private void UpdateCoins()
		{
		}

		private void UpdateCollectedCoins()
		{
		}

		private void ShowSeasonHuntProgressAnimation()
		{
		}
	}
}
