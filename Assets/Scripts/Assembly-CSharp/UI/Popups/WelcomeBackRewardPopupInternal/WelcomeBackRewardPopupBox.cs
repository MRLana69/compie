using System;
using System.Runtime.CompilerServices;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace UI.Popups.WelcomeBackRewardPopupInternal
{
	public abstract class WelcomeBackRewardPopupBox : MonoBehaviour
	{
		protected const string ITEM_FORMAT = "{0} {1}";

		[SerializeField]
		protected WelcomeBackRewardItemButton _welcomeBackRewardItemButtonPrefab;

		[CompilerGenerated]
		private Action m_OnItemGiven;

		[CompilerGenerated]
		private OnItemButtonClicked m_OnButtonClicked;

		public event Action OnItemGiven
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

		public event OnItemButtonClicked OnButtonClicked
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

		protected WelcomeBackRewardItemButton SpawnButton(WelcomeBackRewardItemButton welcomeBackRewardItemButtonPrefab, Transform parent)
		{
			return null;
		}

		protected string GetDescriptionOfItem(WelcomeBackRewardItemPayload welcomeBackRewardItemPayload)
		{
			return null;
		}

		protected string GetDescriptionOfItem(CelebrationRewardType itemType, int amount)
		{
			return null;
		}

		protected void InvokeOnItemGiven()
		{
		}

		protected void InvokeOnButtonClicked(WelcomeBackRewardItemPayload welcomeBackRewardItemPayload)
		{
		}
	}
}
