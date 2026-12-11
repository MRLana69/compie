using System;
using Info;
using SYBO.Subway.Pickups;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States.Settings
{
	public class PogostickStateSettings : ScriptableSingleton<PogostickStateSettings>
	{
		[Serializable]
		public class PickupWeight
		{
			public UpgradeType UpgradeType;

			public PickupType PickupType;
		}

		[SerializeField]
		private float _jumpHeight;

		[SerializeField]
		private float _jumpDistance;

		[SerializeField]
		private float _characterChangeTrackLength;

		[SerializeField]
		private float _finalJumpSpeed;

		[SerializeField]
		private int _rows;

		[SerializeField]
		private int _startRowPosition;

		[SerializeField]
		private int _endRowPosition;

		[SerializeField]
		private PickupWeight[] _pickupList;

		[SerializeField]
		private AnimationCurve _jumpCurve;

		[SerializeField]
		private AnimationCurve _cameraCurve;

		[SerializeField]
		private AnimationCurve _cameraAimFollowCurve;

		[SerializeField]
		private float _fadeInPosition;

		[SerializeField]
		private float _hangtimePosition;

		[SerializeField]
		private float _smoothCameraXDuration;

		[SerializeField]
		private Vector3 _cameraAimOffset;

		public float JumpHeight => 0f;

		public float JumpDistance => 0f;

		public float CharacterChangeTrackLength => 0f;

		public float FinalJumpSpeed => 0f;

		public int Rows => 0;

		public int StartRowPosition => 0;

		public int EndRowPosition => 0;

		public PickupWeight[] PickupList => null;

		public AnimationCurve JumpCurve => null;

		public AnimationCurve CameraCurve => null;

		public AnimationCurve CameraAimFollowCurve => null;

		public float FadeInPosition => 0f;

		public float HangtimePosition => 0f;

		public float SmoothCameraXDuration => 0f;

		public Vector3 CameraAimOffset => default;
	}
}
