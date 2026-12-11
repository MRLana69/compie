using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class TutorialEventCoins : Slice
	{
		private const string HeadlineKey = "ui.eventCoins.name";

		private const string InfoText1Key = "ui.eventCoins.aboutEventCoins_01";

		private const string InfoText2Key = "ui.eventCoins.aboutEventCoins_02";

		private const string InfoText3Key = "ui.eventCoins.aboutEventCoins_03";

		[SerializeField]
		private TextMeshProLocalized _headlineText;

		[SerializeField]
		private TextMeshProLocalized infoText1;

		[SerializeField]
		private TextMeshProLocalized infoText2;

		[SerializeField]
		private TextMeshProLocalized infoText3;

		[Space]
		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private UITimeUpdater _timer;

		public override void PrepareShow()
		{
		}

		private void UpdateTexts()
		{
		}

		private void HandleClose()
		{
		}

		private void OnDisable()
		{
		}
	}
}
