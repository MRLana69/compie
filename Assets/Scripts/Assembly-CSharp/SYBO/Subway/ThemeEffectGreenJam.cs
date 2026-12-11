using System.Collections;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeEffectGreenJam : ThemeEffectMeshShader
	{
		[SerializeField]
		private string _challengeId;

		[SerializeField]
		private Transform _treesRoot;

		[SerializeField]
		private Transform _flowersRoot;

		[SerializeField]
		private float _delayTime;

		[SerializeField]
		private ParticleSystem[] _particles;

		[SerializeField]
		private ParticleSystem[] _delayedParticles;

		private int _completedTiers;

		private int _totalTiers;

		private float WorldGrayValue
		{
			set
			{
			}
		}

		public override void Initialize(Transform root)
		{
		}

		public override void OnEnable()
		{
		}

		protected override void OnBoardEnabled()
		{
		}

		private void OnMilestoneCompleted(Milestone milestone)
		{
		}

		private IEnumerator TriggerMilestone(bool full)
		{
			return null;
		}

		protected override void OnUpdateActiveEffect()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
