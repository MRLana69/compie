using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class PogostickEffectsController : MonoBehaviour
	{
		[SerializeField]
		private float _cloudRotationIntensity;

		[SerializeField]
		private SmoothFollow _cloud;

		[SerializeField]
		private ModelAttachPointType _cloudAttachPoint;

		[SerializeField]
		private float _extraRotationSpeed;

		[SerializeField]
		private float _extraRotationOffset;

		private void LateUpdate()
		{
		}

		public void AttachToPogostick(ModelAttachPoints modelAttachPoints)
		{
		}

		public void Dettach()
		{
		}
	}
}
