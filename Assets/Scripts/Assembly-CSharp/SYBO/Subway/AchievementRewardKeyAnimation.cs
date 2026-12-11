using UnityEngine;

namespace SYBO.Subway
{
	public class AchievementRewardKeyAnimation : MonoBehaviour
	{
		[SerializeField]
		private float _yRotateSpeed;

		[SerializeField]
		private float _yBounceAmp;

		[SerializeField]
		private float _yBounceSpeed;

		[SerializeField]
		private float _timeOffset;

		private Vector3 _initialTransform;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
