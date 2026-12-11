using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class DynamicBackgroundSettings
	{
		public enum ParticleDirection
		{
			ByContext = 0,
			Regular = 1,
			Reversed = 2
		}

		public bool ShowParticles;

		public ParticleDirection Direction;

		public bool ChangeParticleSpeed;

		public float ParticleSpeedChangeTime;

		public AnimationCurve ParticleSpeedChangeCurve;
	}
}
