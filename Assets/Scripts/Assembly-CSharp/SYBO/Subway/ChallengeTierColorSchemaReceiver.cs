using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ChallengeTierColorSchemaReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _progressBarFill;

		[SerializeField]
		private Image _progressBarOverlay;

		[SerializeField]
		private TextMeshProUGUI _claimText;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
