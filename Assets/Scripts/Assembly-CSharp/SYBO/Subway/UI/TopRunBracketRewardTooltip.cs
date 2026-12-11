using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class TopRunBracketRewardTooltip : SimpleTooltip<TopRunRewardsTooltipData>
	{
		[SerializeField]
		private TextMeshProLocalized _titleLocalized;

		[SerializeField]
		private TextMeshProLocalized _descriptionLocalized;

		[SerializeField]
		private Color _descriptionPointsColor;

		[SerializeField]
		private Color _descriptionMaxUsersColor;

		[SerializeField]
		private BaseRewardWidget _rewardInfoWidgetPrefab;

		[SerializeField]
		private UIElementSpawner _spawner;

		private const string RewardPopoverHeaderAllCaps = "ui.toprun.rewardPopoverHeaderAllCaps";

		private const string RewardPopoverScorePointsKey = "ui.toprun.rewardPopoverScorePoints";

		private const string RewardPopoverMaxUsersKeySingular = "ui.toprun.rewardPopoverPlayersSingular";

		private const string RewardPopoverMaxUsersKeyPlural = "ui.toprun.rewardPopoverPlayersPlural";

		private List<BaseRewardWidget> _rewardInfoWidgets;

		protected override void OnInitialize(TopRunRewardsTooltipData data)
		{
		}

		private void OnDisable()
		{
		}

		private void SetTexts()
		{
		}

		private string GetTitle()
		{
			return null;
		}

		private string GetDescription()
		{
			return null;
		}
	}
}
