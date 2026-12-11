using SYBO.Components.UI.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway.UI.Schemas
{
	public class ChallengeHeaderWidgetColorSchemaReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private Image _glow;

		[SerializeField]
		private TextMeshProUGUI _headline;

		[SerializeField]
		private TextMeshProUGUI _secondaryHeadline;

		[SerializeField]
		private TimerColorReceiver _timerColorReceiver;

		[SerializeField]
		private Image _bubbleBackgroundImage;

		[SerializeField]
		private Image _beamsImage;

		[SerializeField]
		private SquareRepeatImageEffect _repeatngStripesImage;

		private ChallengeWidgetColorSchema _schema;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
