using UnityEngine;

namespace SYBO.Subway
{
	public class MenuLootboxController : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private float _animatorBoostSpeed;

		[SerializeField]
		private bool _hasStars;

		public bool HasStars => false;

		public void SqueezeBox()
		{
		}

		public void OpenBox()
		{
		}

		public void OverrideOnSpeedup()
		{
		}
	}
}
