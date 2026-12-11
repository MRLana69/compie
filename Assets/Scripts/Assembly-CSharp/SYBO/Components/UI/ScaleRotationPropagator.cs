using UnityEngine;

namespace SYBO.Components.UI
{
	public class ScaleRotationPropagator : BasePropagator<RectTransform>
	{
		private Vector3 _lastFrameLocalScale;

		private Quaternion _lastFrameRotation;

		protected override bool HasPropertiesChanged => false;

		protected override void Sync()
		{
		}
	}
}
