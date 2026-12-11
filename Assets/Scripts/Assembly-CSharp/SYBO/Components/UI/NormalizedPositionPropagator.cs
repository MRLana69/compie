namespace SYBO.Components.UI
{
	public class NormalizedPositionPropagator : BasePropagator<NormalizedPositionController>
	{
		public float XPositionNormalized;

		public float YPositionNormalized;

		private float _lastFrameXPositionNormalized;

		private float _lastFrameYPositionNormalized;

		protected override bool HasPropertiesChanged => false;

		protected override void Sync()
		{
		}
	}
}
