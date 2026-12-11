using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class WorldTourHeaderWidget : WorldTourCategoryWidget
	{
		[SerializeField]
		private SYBOButton _infoButton;

		[SerializeField]
		private TextMeshProLocalized _cityNameText;

		[SerializeField]
		private UITimeIndicator _themeTimer;

		[SerializeField]
		private GameObject _ecContainer;

		[SerializeField]
		private GameObject _seasonTimerContainer;

		private void Awake()
		{
		}

		private void OnInfoButtonPressed()
		{
		}

		public override void Initialize(ChallengeUiCategory setup, bool isEmptyCategory)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
