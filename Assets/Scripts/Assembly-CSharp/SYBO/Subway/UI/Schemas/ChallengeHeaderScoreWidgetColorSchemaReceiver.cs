using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway.UI.Schemas
{
	public class ChallengeHeaderScoreWidgetColorSchemaReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private TextMeshProUGUI _scoreText;

		[SerializeField]
		private TextMeshProUGUI _score;

		[SerializeField]
		private Image _scoreBackground;

		[SerializeField]
		private Image _bottomBannerBackgroundTop;

		[SerializeField]
		private Image _bottomBannerBackgroundBottom;

		private ChallengeWidgetColorSchema _schema;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
