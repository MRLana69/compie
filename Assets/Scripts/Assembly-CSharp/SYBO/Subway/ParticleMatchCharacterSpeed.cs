using UnityEngine;

namespace SYBO.Subway
{
	public class ParticleMatchCharacterSpeed : MonoBehaviour
	{
		[SerializeField]
		private float _speedMultiplier;

		private ParticleSystem _particleSystem;

		private MainCharacterSystem _mainCharacterSystem;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
