using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraConfig : ScriptableObject
	{
		[SerializeField]
		private int _priority;

		[SerializeField]
		private Vector3 _speed;

		[SerializeField]
		private Vector3 _offset;

		[SerializeField]
		private Vector3 _offsetBias;

		[SerializeField]
		private float _fieldOfView;

		[SerializeField]
		private bool _applyInstantly;

		[SerializeField]
		private List<CameraModifier> _modifiers;

		public int Priority => 0;

		public Vector3 Speed => default;

		public Vector3 Offset => default;

		public Vector3 OffsetBias => default;

		public float FieldOfView => 0f;

		public bool ApplyInstantly => false;

		public void ApplyModifiers(CameraContext context)
		{
		}
	}
}
