using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class Pickup : MonoBehaviour
	{
		[SerializeField]
		private Transform _decorationParent;

		[SerializeField]
		private string _pickupId;

		[SerializeField]
		[Space]
		private EventChannel _onPickupEvent;

		[SerializeField]
		private Transform _pickupRootTransform;

		[SerializeField]
		protected BoolVariable _isAlive;

		[SerializeField]
		private PickupRotator _rotator;

		private bool _shouldDecorate;

		public bool IsInAir { get; set; }

		public PickupRotator Rotator => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public virtual void PickUp(CharacterMotor motor)
		{
		}

		protected virtual void OnPickedUp()
		{
		}

		protected void Despawn()
		{
		}
	}
}
