using UnityEngine;

namespace SYBO.Subway
{
	public class BushCollisionEffectController : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem _leavesEffect;

		[SerializeField]
		private float _activeTime;

		private float _timer;

		private void Awake()
		{
		}

		public void ApplyTheme(ThemeConfig themeConfig)
		{
		}

		public void SpawnLeaves(bool enabled)
		{
		}

		private void Update()
		{
		}
	}
}
