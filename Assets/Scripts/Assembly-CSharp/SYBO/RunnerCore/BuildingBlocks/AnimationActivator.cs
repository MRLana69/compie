using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class AnimationActivator : MonoBehaviour
	{
		[SerializeField]
		private CharacterTrigger _triggerOrNull;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _triggerName;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}
	}
}
