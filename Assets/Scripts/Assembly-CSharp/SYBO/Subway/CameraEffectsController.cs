using SYBO.Components.Pooling;
using UnityEngine;

namespace SYBO.Subway
{
	public class CameraEffectsController : MonoBehaviour
	{
		[SerializeField]
		private string _effectsPoolName;

		[SerializeField]
		private Transform _reviveEffectParent;

		[SerializeField]
		private Transform _speedStripesParent;

		[SerializeField]
		private ParticleSystem _reviveEffectPrefab;

		[SerializeField]
		private GameObject _speedStripesEffect;

		private ParticleSystem _reviveEffect;

		private SpawnPool _pool;

		private SpeedStripesEffectController _speedStripes;

		private void Start()
		{
		}

		public void PlayReviveEffect()
		{
		}

		public void PlaySpeedStripes()
		{
		}

		public void StopSpeedStripes()
		{
		}

		private void StopEffect(Transform effectTransform)
		{
		}

		private void CreateEffectsPool()
		{
		}
	}
}
