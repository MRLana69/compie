using System.Collections;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ScoreMultiplierEffects : MonoBehaviour
	{
		private const char MultiplierPrefix = 'x';

		[SerializeField]
		private TextMeshProUGUI _label;

		[SerializeField]
		private float _countupTime;

		[SerializeField]
		private Color _idleColor;

		[SerializeField]
		private Color _scoreBoosterBlinkColor;

		[SerializeField]
		private Color _scoreDoublerPowerupBlinkColor;

		[SerializeField]
		private Color _mysteryPowerupColor;

		[SerializeField]
		private float _blinkFrequency;

		[SerializeField]
		private float _mysteryBlinkFrequency;

		[SerializeField]
		private float _boosterBlinkingDuration;

		private Coroutine _boosterBlinkingRoutine;

		private Coroutine _doublerBlinkingRoutine;

		private Coroutine _mysteryMultiplierBlinkingRoutine;

		private float _boosterBlinkTime;

		private int _lastMultiplier;

		private int _multiplierDisplayValue;

		private Tweener _tweener;

		private StringBuilder _stringBuilder;

		private Color NonBlinkColor => default;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Initialize(StringBuilder stringBuilder)
		{
		}

		private void Update()
		{
		}

		private void TryRefreshMultiplierText()
		{
		}

		private void UpdateMultiplierValue(bool immediate)
		{
		}

		private void HandleBaseMultiplierChanged()
		{
		}

		private IEnumerator DoBoosterBlinking()
		{
			return null;
		}

		private IEnumerator DoDoublerPowerupBlinking()
		{
			return null;
		}

		private IEnumerator DoMysteryPowerupBlinking()
		{
			return null;
		}

		private void HandleScoreBoosterTierChanged(int newValue)
		{
		}

		private void HandleDoubleScorePowerupActiveChanged(bool active)
		{
		}

		private void HandleOnMysteryMultiplierValueChanged(int newValue)
		{
		}
	}
}
