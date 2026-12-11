using UnityEngine;

namespace SYBO.Components.UI
{
	public class AlphaPropagator : BasePropagator<CanvasGroup>
	{
		public float Alpha;

		private float _lastFrameAlpha;

		protected override bool HasPropertiesChanged => false;

		protected override void Sync()
		{
		}
	}
}
