using UnityEngine;

namespace SYBO.Subway
{
	public class FilledBackgroundLayer : BackgroundLayerController
	{
		public FilledBackgroundLayer(Transform parent, BackgroundLayer layerConfig, Material baseMaterial)
			: base(null, null, null)
		{
		}

		protected override void Prepare_Internal()
		{
		}

		public override void Update(float delta)
		{
		}
	}
}
