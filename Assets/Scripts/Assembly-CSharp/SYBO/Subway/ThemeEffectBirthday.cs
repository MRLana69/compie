using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeEffectBirthday : ThemeEffectBaseChallenge
	{
		[SerializeField]
		private string _challengeId;

		[SerializeField]
		private ParticleSystem[] _particles;

		public override void Initialize(Transform root)
		{
		}

		protected override void OnUpdateActiveEffect()
		{
		}

		protected override void StartEffect()
		{
		}

		public override void Stop()
		{
		}

		public override void OnEnable()
		{
		}

		public override void OnDisable()
		{
		}

		private void OnMilestoneCompleted(Milestone milestone)
		{
		}

		private void PlayMilestoneEffects()
		{
		}
	}
}
