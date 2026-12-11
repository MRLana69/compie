using System;
using System.Collections.Generic;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraJumpModifier : CameraModifier
	{
		[Serializable]
		private class AbilityWrapper
		{
			public CharacterAbilityBlueprint Ability;

			public float OffsetFactor;
		}

		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private List<AbilityWrapper> _abilitySettings;

		private AbilityWrapper _activeSettings;

		private int _lastJump;

		private CharacterMotor CharacterMotor => null;

		public override bool Apply(CameraContext context)
		{
			return false;
		}

		private AbilityWrapper GetAbilitySettings()
		{
			return null;
		}
	}
}
