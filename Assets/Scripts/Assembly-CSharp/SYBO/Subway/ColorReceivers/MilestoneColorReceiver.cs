using SYBO.Components.UI.Effects;
using SYBO.Subway.UI.Schemas;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway.ColorReceivers
{
	public class MilestoneColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private GradientImageEffect _iconBackgroundGradient;

		[SerializeField]
		private Image _iconBrackground;

		[SerializeField]
		private MilestoneColorData _defaultColorData;

		public override void ApplySchema(UIColorSchema schema)
		{
		}

		public void ApplyDefaultColors()
		{
		}

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
