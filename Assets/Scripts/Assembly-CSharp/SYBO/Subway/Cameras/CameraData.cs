using System;
using UnityEngine;

namespace SYBO.Subway.Cameras
{
	[Serializable]
	public class CameraData
	{
		public static readonly CameraDataMode CAMERA_MODE_DEFAULT;

		public static readonly float FIELD_OF_VIEW_DEFAULT;

		public static readonly Vector3 CAMERA_TARGET_OFFSET_DEFAULT;

		public static readonly Vector3 CAMERA_POSITION_OFFSET_DEFAULT;

		public static readonly Vector3 CAMERA_TARGET_OFFSET_SMOOTH_TIME_DEFAULT;

		public static readonly Vector3 CAMERA_POSITION_OFFSET_SMOOTH_TIME_DEFAULT;

		public static readonly float TRANSFORM_TWEEN_DURATION;

		public static readonly float FIELD_OF_VIEW_SMOOTH_TIME_DEFAULT;

		[SerializeField]
		internal CameraDataMode _cameraDataMode;

		[SerializeField]
		internal bool _useLastGroundedY;

		[SerializeField]
		internal bool _dontMoveInY;

		[SerializeField]
		internal SmoothDampFloat _fieldOfView;

		[SerializeField]
		internal Vector3 _cameraTargetOffset;

		[SerializeField]
		internal Vector3 _cameraTargetOffsetSmoothTime;

		[SerializeField]
		internal Vector3 _cameraPositionOffset;

		[SerializeField]
		internal Vector3 _cameraPositionOffsetSmoothTime;

		[SerializeField]
		private float _transformTweenDuration;

		public CameraDataMode CameraDataMode
		{
			get
			{
				return CameraDataMode.CameraUpdateEnabled_IgnoreMe;
			}
			internal set
			{
			}
		}

		public bool UseLastGroundedY => false;

		public bool DontMoveInY => false;

		public SmoothDampFloat FieldOfView
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Vector3 CameraTargetOffset => default;

		public Vector3 CameraTargetOffsetSmoothTime => default;

		public Vector3 CameraPositionOffset
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 CameraPositionOffsetSmoothTime => default;

		public float TransformTweenDuration => 0f;
	}
}
