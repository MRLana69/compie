using System.Collections;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class ModularBackgroundSlice : Slice
	{
		[SerializeField]
		private ModularBackgroundColorReceiver _colorReceiver;

		[SerializeField]
		private RectTransform _raysTransform;

		[SerializeField]
		private float _raysRotationSpeed;

		[SerializeField]
		private RectTransform _raysTransform_02;

		[SerializeField]
		private float _raysRotationSpeed_02;

		[SerializeField]
		private BackgroundCylinderParticles _cylinderParticles;

		[SerializeField]
		private BackgroundCylinderParticles _cylinderParticlesReversed;

		private DynamicBackgroundSettings _backgroundSettings;

		private BackgroundCylinderParticles _usedParticles;

		private float _rotationDelta;

		private float _rotationDelta_02;

		public override void PrepareShow()
		{
		}

		public override void UpdateContext()
		{
		}

		private void Update()
		{
		}

		private void UpdateBackground()
		{
		}

		private void SelectParticles(ModularBackgroundStateInfo stateInfo)
		{
		}

		private void SetupParticles(DynamicBackgroundSettings backgroundSettings)
		{
		}

		private IEnumerator AdjustParticleSpeed()
		{
			return null;
		}
	}
}
