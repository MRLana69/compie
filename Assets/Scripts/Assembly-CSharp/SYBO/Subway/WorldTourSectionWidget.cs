using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class WorldTourSectionWidget : WorldTourCategoryWidget
	{
		[SerializeField]
		private GameObject _emptySectionContainer;

		[SerializeField]
		private TextMeshProLocalized _emptySectionText;

		[SerializeField]
		private LayoutElement _layout;

		[SerializeField]
		private float _emptySectionAddedHeight;

		public override void Initialize(ChallengeUiCategory setup, bool isEmptyCategory)
		{
		}

		private string GetEmptySectionText()
		{
			return null;
		}
	}
}
