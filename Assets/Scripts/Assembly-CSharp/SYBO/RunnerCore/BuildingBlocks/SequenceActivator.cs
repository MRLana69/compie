using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class SequenceActivator : MonoBehaviour
	{
		[SerializeField]
		private CharacterTrigger _triggerOrNull;

		[SerializeField]
		private float _interval;

		[SerializeField]
		private bool _hideAllByDefault;

		private float _timer;

		private bool _running;

		private int _activeIndex;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}
	}
}
