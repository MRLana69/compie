using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class GliderAbility : CharacterAbilityBlueprint
	{
		[SerializeField]
		private float _glideTime;

		[SerializeField]
		private AnimationCurve _glidingCurve;

		[SerializeField]
		private ToggleFloat _gravity;

		public ToggleFloat MinSpeedAddition { get; }

		public ToggleFloat MaxSpeedAddition { get; }

		public ToggleFloat GravityMultiplier { get; }

		public float GlideTime => 0f;

		public AnimationCurve GlidingCurve => null;

		public float Gravity => 0f;

		public bool GravityOn => false;
	}
}
