using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class BlendShapeListener : MonoBehaviour
	{
		[Serializable]
		public class BlendShapeConnection
		{
			public BlendShapeControlParameter Source;

			public int TargetIndex;

			public bool Disabled { get; set; }
		}

		public enum BlendShapeControlParameter
		{
			Position_X = 0,
			Position_Y = 1,
			Position_Z = 2,
			Rotation_X = 3,
			Rotation_Y = 4,
			Rotation_Z = 5,
			Scale_X = 6,
			Scale_Y = 7,
			Scale_Z = 8
		}

		[SerializeField]
		private BlendShapeConnection[] _connections;

		[SerializeField]
		private bool _adjustBlendShapes;

		private SkinnedMeshRenderer _renderer;

		private Transform _blendShapeController;

		private void Awake()
		{
		}

		public virtual void AssignController(Transform blendShapeController)
		{
		}

		public void SetBlendShapeEnabled(int index, bool enabled)
		{
		}

		private void Update()
		{
		}

		private float GetAdjustedValue(float value)
		{
			return 0f;
		}

		private float GetParameterValue(BlendShapeControlParameter parameter)
		{
			return 0f;
		}
	}
}
