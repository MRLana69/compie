using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class WorldTourCategoryWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _label;

		[SerializeField]
		private TextMeshProLocalized _subLabel;

		protected ChallengeUiCategory _categorySetup;

		public virtual void Initialize(ChallengeUiCategory setup, bool isEmptyCategory)
		{
		}

		private string GetLabelText()
		{
			return null;
		}

		private string GetSubLabelText()
		{
			return null;
		}

		protected void HideSubLabel()
		{
		}
	}
}
