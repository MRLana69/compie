using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class FallingSnowThemeEffect : ThemeEffect
	{
		[SerializeField]
		private ParticleSystem _snowPrefab;

		private ParticleSystem _snow;

		[SerializeField]
		private float zOffset;

		private Vector3 _snowOriginalPosition;

		public override void Initialize(Transform root)
		{
		}

		private void Game_OnGameStarted()
		{
		}

		private void Game_OnGameEnded()
		{
		}

		public override void UpdateEffect()
		{
		}
	}
}
