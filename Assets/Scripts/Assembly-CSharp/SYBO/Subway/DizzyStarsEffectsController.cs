using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class DizzyStarsEffectsController : MonoBehaviour
	{
		[SerializeField]
		private float _heightOffset;

		[SerializeField]
		private ModelAttachPointType _dizzyStarsAttachPoint;

		private Transform _characterTransform;

		private Transform _targetTransform;

		public void AttachToCharacter(Transform characterTransform, ModelAttachPoints attachPoints)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
