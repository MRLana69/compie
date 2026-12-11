using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class PowerupPickupAnimation : MonoBehaviour
	{
		[SerializeField]
		private EventChannel[] _powerupPickupEvents;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Transform _graphics;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void StartAnimation()
		{
		}
	}
}
