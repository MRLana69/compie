using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class BackgroundLabelColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _bg;

		[SerializeField]
		private TextMeshProUGUI _text;

		private BackgroundLabelColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
