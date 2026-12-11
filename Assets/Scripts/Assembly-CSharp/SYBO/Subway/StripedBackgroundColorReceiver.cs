using SYBO.Components.UI.Effects;
using SYBO.Subway.UI.Schemas;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class StripedBackgroundColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _borderOutline;

		[SerializeField]
		private Image _borderShadowBottom;

		[SerializeField]
		private Image _borderShadowLeft;

		[SerializeField]
		private Image _borderShadowRight;

		[SerializeField]
		private Image _borderHighlightTop;

		[Space]
		[SerializeField]
		private Image _backgroundShadow;

		[SerializeField]
		private Image _baseColorBg;

		[SerializeField]
		private GradientImageEffect _gradientBg;

		[SerializeField]
		private Image[] _stripesBg;

		[SerializeField]
		private SquareRepeatImageEffect _stripesFX;

		[SerializeField]
		private Image _glowBg;

		private StripedBackgroundColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
