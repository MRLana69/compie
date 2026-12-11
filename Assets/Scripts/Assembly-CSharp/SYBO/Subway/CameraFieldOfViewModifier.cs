using System;
using System.Collections.Generic;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraFieldOfViewModifier : CameraModifier
	{
		[Serializable]
		private class AbilityWrapper
		{
			public static readonly AbilityWrapper Empty;

			public CharacterAbilityBlueprint Ability;

			public int FieldOfViewOffset;
		}

		[SerializeField]
		private float _smoothSpeed;

		[SerializeField]
		private List<AbilityWrapper> _abilitySettings;

		private CharacterMotorAbilities _abilities;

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
