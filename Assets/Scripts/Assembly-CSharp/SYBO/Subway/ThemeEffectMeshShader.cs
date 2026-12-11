using DG.Tweening;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeEffectMeshShader : ThemeEffectSegments
	{
		[SerializeField]
		private float _smoothStepStart;

		[SerializeField]
		private float _smoothStepEnd;

		[SerializeField]
		private float _greySmoothMultiplier;

		[SerializeField]
		private float _meshSmoothMultiplier;

		[SerializeField]
		private float _spawnTime;

		private Tweener _activationTweener;

		public override void Initialize(Transform root)
		{
		}

		protected override void StartEffect()
		{
		}

		private void EffectSizeUpdate(float value)
		{
		}

		public override void Stop()
		{
		}

		protected override void OnUpdateActiveEffect()
		{
		}
	}
}
