using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CharacterTrigger : TriggerBase
	{
		private enum TriggerState
		{
			Ready = 0,
			Entered = 1,
			Exited = 2
		}

		public enum ColliderType
		{
			Default = 0,
			LowCell = 1,
			Custom = 9999
		}

		[SerializeField]
		private ColliderType _colliderType;

		[SerializeField]
		private bool _triggerOnce;

		[SerializeField]
		private bool _forceComplete;

		public bool DetectCollisions;

		private Collider _lastCollider;

		private TriggerState _state;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		private void HandleOnTriggerExit(Collider other)
		{
		}

		private void MakeBoxCollider(Vector3 offset, Vector3 size)
		{
		}
	}
}
