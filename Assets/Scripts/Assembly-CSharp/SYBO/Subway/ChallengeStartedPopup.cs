using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeStartedPopup : Slice
	{
		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private TextMeshProLocalized _descriptionText;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private ImageLoader _mainImageLoader;

		[SerializeField]
		private SYBOButton _viewButton;

		[SerializeField]
		private ChallengeHeaderWidgetColorSchemaReceiver _colorReceiver;

		private ChallengeInstanceData _challengeInstance;

		private string _popupTextKey;

		public override void PrepareShow()
		{
		}

		private void Populate(string challengeId)
		{
		}

		public override void PrepareHide()
		{
		}

		private void HandleViewClicked()
		{
		}

		private string GetLocalizedHeaderText()
		{
			return null;
		}

		private string GetLocalizedDescriptionText()
		{
			return null;
		}
	}
}
