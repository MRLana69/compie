using SYBO.Components.UI.Effects;
using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ThumbnailColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _baseBg;

		[SerializeField]
		private Image _glowBg;

		[SerializeField]
		private GradientImageEffect _gradientBg;

		[SerializeField]
		private TextMeshProUGUI _text;

		private ThumbnailColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
