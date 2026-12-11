using SYBO.Components.UI.Effects;
using SYBO.Subway.UI.Schemas;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ModularBackgroundColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _background;

		[SerializeField]
		private Image _glow;

		[SerializeField]
		private SquareRepeatImageEffect _rays;

		[SerializeField]
		private SquareRepeatImageEffect _rays_02;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
