using System;
using System.Collections.Generic;
using System.Globalization;
using SYBO.Auth.Meta;
using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.State;
using UnityEngine;

namespace SYBO.Subway
{
	public class DropdownPanel : MonoBehaviour
	{
		private class QueuedDropdown
		{
			public Dropdown.DropdownType Type;

			public Action<Dropdown> InitializeDropdown;
		}

		private const string ConnectedToKey = "ui.dropdown.connectedTo";

		private const string DisconnectedFromKey = "ui.dropdown.disconnectedFrom";

		[SerializeField]
		private RectTransform _dropdownRoot;

		[SerializeField]
		private EventChannelBool _dropdownAllowedEvent;

		[SerializeField]
		private EventChannelString _genericDropdownShow;

		[SerializeField]
		private EventChannelAchievement _achievementCompleteEvent;

		[SerializeField]
		private EventChannel _playNormalDropdownSound;

		[SerializeField]
		private EventChannel _playSpecialDropdownSound;

		private Queue<QueuedDropdown> _dropdownQueue;

		private Dropdown _activeDropdown;

		private Dropdown[] _dropdownInstances;

		private bool _isInitialized;

		private LegacyEventLibrary _eventLibrary;

		public bool AreDropdownsAllowed { get; private set; }

		private CharactersManager CharactersController => null;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void SubscribeToEvents()
		{
		}

		private void UnsubscribeFromEvents()
		{
		}

		private void HandleOnDropdownsAllowed(bool allowed)
		{
		}

		public void InitializeWidgets(Dropdown[] widgets)
		{
		}

		private void DestroyDropdowns()
		{
		}

		private void Update()
		{
		}

		private void QueueDropdown(Dropdown.DropdownType type, Action<Dropdown> buildDropdownCallback)
		{
		}

		private void Show(Dropdown.DropdownType type, Action<Dropdown> buildDropdownCallback)
		{
		}

		public Dropdown GetDropdown(Dropdown.DropdownType type)
		{
			return null;
		}

		private void HandleDropdownHidden()
		{
		}

		private void HandleWordHuntProgress()
		{
		}

		private void HandleWordHuntComplete()
		{
		}

		private void HandleCharacterHuntProgress()
		{
		}

		private void HandleCharacterHuntComplete()
		{
		}

		private void HandleSeasonHuntRewardUnlocked(SeasonHuntTier tier)
		{
		}

		private void HandleMissionComplete(MissionEntry mission)
		{
		}

		private void HandleOnMissionSetComplete(MissionSetData missionSet)
		{
		}

		private void HandleGenericDropdown(string text)
		{
		}

		private void HandleCurrencyReward(Currency currency, int amount, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		public void HandleUserWarning(UserWarning info)
		{
		}

		private void HandleAchievementComplete(Achievement achievement)
		{
		}

		private void HandleOnCharacterAdded(CharacterOutfitIdentifier characterOutfitIdentifier, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void HandleOnConnectedToSocialProvider(AuthProvider authProvider)
		{
		}

		private void HandleOnDisconnectedFromSocialProvider(AuthProvider authProvider)
		{
		}

		private void HandleChallengeMilestoneCompleted(Milestone milestone)
		{
		}

		private void OnDeferredPurchaseArrived()
		{
		}

		private void OnLocalizationFailed(CultureInfo culture)
		{
		}
	}
}
