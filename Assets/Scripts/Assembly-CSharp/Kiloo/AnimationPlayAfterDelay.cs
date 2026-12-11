using System.Collections;
using UnityEngine;

namespace Kiloo
{
	public class AnimationPlayAfterDelay : MonoBehaviour
	{
		[SerializeField]
		private BaseTimeDelay _timeDelay;

		[SerializeField]
		private Animation _animation;

		public void OnEnable()
		{
		}

		private IEnumerator PlayAnimationAfterDelay()
		{
			return null;
		}
	}
}
