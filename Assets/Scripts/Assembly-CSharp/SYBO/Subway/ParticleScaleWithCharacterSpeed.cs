using UnityEngine;

namespace SYBO.Subway
{
	public class ParticleScaleWithCharacterSpeed : MonoBehaviour
	{
		[SerializeField]
		private float _scaleMultiplierX;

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
