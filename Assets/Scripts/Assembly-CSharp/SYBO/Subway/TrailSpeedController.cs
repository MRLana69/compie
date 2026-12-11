using UnityEngine;

namespace SYBO.Subway
{
	public class TrailSpeedController : MonoBehaviour
	{
		private enum ParticleSpeedMode
		{
			StartSpeed = 0,
			SimulationSpeed = 1
		}

		[SerializeField]
		private float _speedMultiplier;

		[SerializeField]
		private ParticleSpeedMode _speedMode;

		[SerializeField]
		private ParticleSystem _particleSystem;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		private void Update()
		{
		}
	}
}
