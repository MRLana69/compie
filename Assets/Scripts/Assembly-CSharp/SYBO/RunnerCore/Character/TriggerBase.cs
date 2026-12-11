using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public abstract class TriggerBase : MonoBehaviour
	{
		public CharacterTriggerEvent OnCharacterEnter;

		public CharacterTriggerEvent OnCharacterExit;
	}
}
