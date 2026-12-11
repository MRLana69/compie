using UnityEngine;
using UnityEngine.Events;

namespace SYBO.RunnerCore.Entities
{
	public class MagneticEntity : MonoBehaviour
	{
		public UnityEvent OnMagnetized;

		[SerializeField]
		private MagnetSystem _magnetSystem;

		private bool _isMagnetized;

		public EntityController Entity { get; private set; }

		public Transform Target { get; private set; }

		public bool IsMagnetized => false;

		private void Awake()
		{
		}

		private void Entity_OnSpawned(EntityController entity)
		{
		}

		public void Magnetize(Transform target)
		{
		}
	}
}
