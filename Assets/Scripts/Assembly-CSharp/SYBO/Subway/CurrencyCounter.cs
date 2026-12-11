using DG.Tweening;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class CurrencyCounter : MonoBehaviour
	{
		[SerializeField]
		private CurrencyType _currencyType;

		[SerializeField]
		private NumberLocalized _valueText;

		[SerializeField]
		private float _countUpTime;

		[SerializeField]
		private Image _currencyIcon;

		[SerializeField]
		private float _bounceTargetSize;

		[SerializeField]
		private float _bounceUpTime;

		[SerializeField]
		private float _bounceDownTime;

		private CurrencyCounterState _currentState;

		private int _targetAmount;

		private int _currentAmount;

		private Sequence _countupSequence;

		private Sequence _bounceSequence;

		private CurrencyCounterState _defaultState;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void HandleProfileChanged(ProfileModel model)
		{
		}

		private void HandleCurrencyUpdated(Currency currency, int amount, RewardOrigin origin)
		{
		}

		public void IncreaseTarget(int increase)
		{
		}

		private void StartLerp()
		{
		}

		private void SetText()
		{
		}

		private void Unlock()
		{
		}

		private void ResetToDefaultState()
		{
		}

		public void SetDirectly()
		{
		}

		public void BounceIcon()
		{
		}

		public void SetDefaultState(CurrencyCounterState newState)
		{
		}

		public void SetState(CurrencyCounterState newState)
		{
		}
	}
}
