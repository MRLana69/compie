using SYBO.Common;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway.Meta.CoreRunner
{
	public class BulletTimeInitiator : MonoBehaviour
	{
		[SerializeField]
		private ToggleAnimationCurve _curve;

		[SerializeField]
		private float _timeScaleTarget;

		[SerializeField]
		private float _duration;

		[SerializeField]
		private UnityEvent _callback;

		public void StartBulletTime()
		{
		}
	}
}
