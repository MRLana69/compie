using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CalendarWidgetColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private BackgroundLabelColorReceiver _backgroundLabelReceiver;

		[SerializeField]
		private TextMeshProUGUI _bodyText;

		[SerializeField]
		private BackgroundLabelColorReceiver _completedOverlayReceiver;

		private CalendarWidgetColorSchema _schema;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
