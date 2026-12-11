using System;
using System.Collections;
using UnityEngine;

namespace SYBO.Subway
{
	public class Magnetizable : MonoBehaviour
	{
		[SerializeField]
		private Transform _rootTransform;

		[SerializeField]
		private bool _onlyMagnetizedBySneakers;

		[SerializeField]
		private Collider _magnetizableCollider;

		[SerializeField]
		private Pickup _associatedPickup;

		private Coroutine _magnetizeCoroutine;

		private Vector3 _sneakersTargetOffset;

		private Action<Magnetizable> _onMagnetizeCompletedCallback;

		public Pickup AssociatedPickup => null;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void StartMagnetizer(Transform goalTransform, Vector3 characterCenter, float speed, bool isSneakersMagnet, Action<Magnetizable> onCompleted)
		{
		}

		private void StopMagnetizer()
		{
		}

		private IEnumerator Magnetize(Transform target, float duration, Vector3 offset)
		{
			return null;
		}
	}
}
