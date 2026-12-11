using UnityEngine;

namespace SYBO.Subway
{
	public class FixedTransform : MonoBehaviour
	{
		[SerializeField]
		private bool _fixPosition;

		[SerializeField]
		private bool _localPosition;

		[SerializeField]
		private Vector3 _position;

		[SerializeField]
		private bool _fixRotation;

		[SerializeField]
		private bool _localRotation;

		[SerializeField]
		private Vector3 _rotation;

		[SerializeField]
		private bool _fixScale;

		[SerializeField]
		private Vector3 _scale;

		private void LateUpdate()
		{
		}
	}
}
