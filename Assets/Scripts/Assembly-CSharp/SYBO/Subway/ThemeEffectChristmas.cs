using System.Collections;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeEffectChristmas : ThemeEffectTextureIndent
	{
		[SerializeField]
		private ParticleSystem _milestoneEffect;

		[SerializeField]
		private string _challengeId;

		[SerializeField]
		private float _explosionDelay;

		[SerializeField]
		private float _explosionSnowPause;

		[SerializeField]
		private ParticleSystem[] _boardParticles;

		private float _snowTrailPauseTimer;

		public override void OnEnable()
		{
		}

		public override void OnDisable()
		{
		}

		private void OnMilestoneCompleted(Milestone milestone)
		{
		}

		private IEnumerator TriggerMilestoneEffect()
		{
			return null;
		}

		protected override void OnBoardEnabled()
		{
		}

		protected override void OnBoardDisabled()
		{
		}

		private IEnumerator delayedCleanParticles()
		{
			return null;
		}

		public override void Initialize(Transform root)
		{
		}

		protected override void OnUpdateActiveEffect()
		{
		}

		protected override bool ShouldIndent()
		{
			return false;
		}
	}
}
