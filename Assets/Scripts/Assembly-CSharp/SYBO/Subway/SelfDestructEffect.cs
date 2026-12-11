using UnityEngine;

namespace SYBO.Subway
{
	public class SelfDestructEffect : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem _particleSystem;

		[SerializeField]
		private float _timeToDestroy;

		[SerializeField]
		private bool _useSpawnPool;

		private float _timer;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
