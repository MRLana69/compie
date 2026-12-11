using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public abstract class CharacterAbilityBlueprint : ScriptableObject
	{
		[SerializeField]
		private string _abilityId;

		public string AbilityID => null;
	}
}
