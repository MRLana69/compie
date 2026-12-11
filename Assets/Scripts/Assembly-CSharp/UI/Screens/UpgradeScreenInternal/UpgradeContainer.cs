using System;
using System.Collections.Generic;
using Info;
using UI.Generic.Layout;
using UI.UpgradesInternal;
using UnityEngine;

namespace UI.Screens.UpgradeScreenInternal
{
	public class UpgradeContainer : MonoBehaviour
	{
		public class UpgradePayload
		{
			public UpgradeType upgradeType;

			public Func<float> getAnimationTime;
		}

		[SerializeField]
		private UISprite _upgradeIcon;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UILabel _iconValue;

		[SerializeField]
		private UILabel _header;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private UpgradeButtonHelper _buttonHelper;

		[SerializeField]
		private Layout _tierLayout;

		[SerializeField]
		private UpgradeTierHelper _originalTierHelper;

		[SerializeField]
		private AnimationCurve _buyableTierAnimationCurve;

		private List<UpgradeTierHelper> _tierHelpers;

		private UpgradePayload _payload;

		private int _price;

		private const string TIER_COMPLETE_SPRITE_NAME = "upgrade_tier_completed";

		private const string TIER_BUYABLE_SPRITE_NAME = "upgrade_tier_active";

		private const string TIER_LOCKED_SPRITE_NAME = "upgrade_tier_slot";

		private const string TIER_BOUGHT_SPRITE_NAME = "upgrade_tier";

		private bool _purchaseInProgress;

		private void SetupColors()
		{
		}

		public void Setup(UpgradePayload payload)
		{
		}

		private void SetupNormalTierBoxes(UpgradeType type)
		{
		}

		private void SetupCompleteTierBoxes(UpgradeType type)
		{
		}

		private void Update()
		{
		}

		private void ResetAnimation()
		{
		}

		private void SetAnimationTime(float time)
		{
		}

		private void LoadTierSection()
		{
		}

		private string GetUpgradeDurationString(UpgradeType type, bool nextValue = true)
		{
			return null;
		}

		public void Refresh()
		{
		}

		public void ButtonClicked()
		{
		}
	}
}
