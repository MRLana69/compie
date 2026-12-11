using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class MovingTrain : MonoBehaviour
	{
		private Transform _characterControllerTransform;

		[SerializeField]
		private float speed;

		[SerializeField]
		private float trainCount;

		[SerializeField]
		private static float autoPilotActivationDistance;

		[SerializeField]
		private AudioClip trianPassClip;

		private static MovingTrainUpdater _updater;

		private static HashSet<MovingTrain> _activeTrains;

		private Transform _transform;

		private Transform _train;

		private BoxCollider _trainCollider;

		private Vector3 _trainColliderInitialSize;

		private TrackObject _trackObject;

		private bool _active;

		private bool _autoPilot;

		private bool _initalized;

		private float _distanceToCameraZ;

		public float Speed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool Active => false;

		public float DistanceToCameraZ => 0f;

		public static int GetActiveTrainCount()
		{
			return 0;
		}

		private void Awake()
		{
		}

		private void CheckInitialize()
		{
		}

		private void OnDestroy()
		{
		}

		private void UpdateTrainCollider()
		{
		}

		private void OnActivate()
		{
		}

		public void UpdateMovingTrain(float gameSpeed, float characterPositionZ, float cameraPositionZ)
		{
		}

		public Vector3 GetTrainModelPosition()
		{
			return default;
		}

		private void OnDeactivate()
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object o)
		{
			return false;
		}

		public static void ActivateAutoPilot()
		{
		}
	}
}
