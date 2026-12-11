using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.State;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class TopMenuBar : MonoBehaviour
	{
		[SerializeField]
		private List<Camera> _cameras;

		[SerializeField]
		private GameObject _currenciesGroup;

		[SerializeField]
		private GameObject _multiplierGroup;

		[SerializeField]
		private GameObject _settingGroup;

		[SerializeField]
		private EventCoinsMiniBar _eventCoinsMiniBar;

		[SerializeField]
		private TextMeshProUGUI _multiplierText;

		[SerializeField]
		private Animator _multiplierAnimator;

		[SerializeField]
		private MultiplierIcon _multiplierIcon;

		[SerializeField]
		private RectTransform _tooltipRoot;

		private bool _temporaryShowEventCoins;

		private TopBarElementsVisibility _currentElements;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private LegacyEventLibrary _eventLibrary;

		public void Show(TopBarElementsVisibility elementsVisibility)
		{
		}

		private void OnCharacterSelectionChanged(CharacterOutfitIdentifier identifier)
		{
		}

		private void OnProfileMerged(ProfileModel profile)
		{
		}

		public void Hide()
		{
		}

		public void Refresh(TopBarElementsVisibility elementsVisibility)
		{
		}

		public int SetRenderingDepth(int depth)
		{
			return 0;
		}

		private IEnumerator WaitAndPlayFlyToAnimation(ScoreMultiplierType type, int amount)
		{
			return null;
		}

		private void PlayFlyToAnimation(ScoreMultiplierType type, int amount, Action callback = null)
		{
		}

		private void RefreshVisibleElements()
		{
		}

		public void ShowEventCoinsTemporary(bool show, bool immediate = true)
		{
		}

		private void ShowEventCoins(bool show)
		{
		}

		public void ShowMultiplierTip()
		{
		}

		public void ShowCurrencyView()
		{
		}

		private void RefreshMultiplierLabel()
		{
		}

		private void HandleOnPopMultiplier()
		{
		}

		private bool IsVisible(TopBarElementsVisibility elementsVisibility, TopBarElementsVisibility value)
		{
			return false;
		}
	}
}
