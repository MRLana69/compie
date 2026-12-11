using DG.Tweening;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class GliderAbilityInstance : CharacterAbilityInstance, IMovementAbility
	{
		private float _originalGravity;

		private AnimationCurve _glideCurve;

		private Tweener _tweener;

		private float _glideTime;

		public float MinSpeedAddition { get; private set; }

		public bool MinSpeedAdditionOn { get; private set; }

		public float MaxSpeedAddition { get; private set; }

		public bool MaxSpeedAdditionOn { get; private set; }

		public float Gravity { get; private set; }

		public bool GravityOn { get; private set; }

		public float GravityMultiplier { get; private set; }

		public bool GravityMultiplierOn { get; private set; }

		public GliderAbilityInstance(GliderAbility abilityBlueprint)
			: base(null)
		{
		}

		public GliderAbilityInstance(float minSpeedAddition, bool minSpeedAdditionOn, float maxSpeedAddition, bool maxSpeedAdditionOn, float gravity, float gravityMultiplier, bool gravityMultiplierOn, float glideTime, AnimationCurve glideCurve, string id)
			: base(null)
		{
		}

		private void Initialize(float minSpeedAddition, bool minSpeedAdditionOn, float maxSpeedAddition, bool maxSpeedAdditionOn, float gravity, float gravityMultiplier, bool gravityMultiplierOn, float glideTime, AnimationCurve glideCurve)
		{
		}

		public void StartGlide()
		{
		}

		public void EndGlide()
		{
		}

		private void UpdateDynamicGravity(float t)
		{
		}
	}
}
