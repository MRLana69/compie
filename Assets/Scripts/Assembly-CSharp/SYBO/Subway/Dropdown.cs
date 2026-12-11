using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class Dropdown : MonoBehaviour
	{
		public enum SoundType
		{
			Normal = 0,
			Special = 1
		}

		public enum DropdownType
		{
			WordHuntProgressDropdown = 0,
			WordHuntCompleteRewardDropdown = 1,
			MissionCompleteDropdown = 2,
			MissionSetCompleteDropdown = 3,
			CurrencyDropdown = 4,
			UserWarningDropdown = 5,
			AchievementCompleteDropdown = 6,
			SeasonHuntRewardDropdown = 7,
			GenericDropdown = 8,
			BoombotUnlockDropdown = 9,
			ChallengeDropdown = 10,
			MaxDropDownTypes = 12
		}

		[SerializeField]
		private SoundType _soundType;

		[SerializeField]
		private DropdownType _dropdownType;

		[SerializeField]
		private List<ViewConfigId> _exclusionsIds;

		[SerializeField]
		private List<ViewConfigId> _exclusiveShowIds;

		[SerializeField]
		private UIAnimation _animation;

		private const string DropDownAnim = "DropDown_Anim_01";

		private Action _onHideFunction;

		private bool _active;

		public SoundType Sound { get; protected set; }

		public DropdownType DropDownType => DropdownType.WordHuntProgressDropdown;

		public List<ViewConfigId> Exclusions => null;

		public List<ViewConfigId> ExclusiveShow => null;

		public virtual void Awake()
		{
		}

		public void Configure(Action onHideFn)
		{
		}

		public bool ShouldShow()
		{
			return false;
		}

		public virtual void Show()
		{
		}

		public void OnDropdownHidden()
		{
		}
	}
}
