using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class FlyingSprite : MonoBehaviour
	{
		[SerializeField]
		protected Image _image;

		[SerializeField]
		private float _fadeStartsAt;

		[SerializeField]
		private float _startScale;

		[SerializeField]
		private float _scaleupEndsAt;

		[SerializeField]
		private AnimationCurve _speedCurve;

		[SerializeField]
		private float _rotationStrength;

		private Sequence _sequence;

		public bool Done { get; private set; }

		public void Init(float delay, float flightTime, Vector3 endPos)
		{
		}

		public void KillSequence()
		{
		}
	}
}
