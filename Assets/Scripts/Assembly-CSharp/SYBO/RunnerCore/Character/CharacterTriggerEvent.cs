using System;
using UnityEngine.Events;

namespace SYBO.RunnerCore.Character
{
	[Serializable]
	public class CharacterTriggerEvent : UnityEvent<CharacterMotor>
	{
	}
}
