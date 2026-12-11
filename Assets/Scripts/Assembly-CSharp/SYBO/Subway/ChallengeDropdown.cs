using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.ColorReceivers;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeDropdown : Dropdown
	{
		[SerializeField]
		private TextMeshProLocalized _infoText;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private MilestoneColorReceiver _milestoneColorReceiver;

		public void Initialize(ChallengeData challenge, MilestoneDisplayData displayData)
		{
		}
	}
}
