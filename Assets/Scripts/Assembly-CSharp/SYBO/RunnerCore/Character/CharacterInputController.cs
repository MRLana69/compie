using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CharacterInputController : MonoBehaviour
	{
		public const float MaximumInputQueueDuration = 0.5f;

		[SerializeField]
		private CharacterMotor _motor;

		[SerializeField]
		private IntReference _moveCounter;

		[SerializeField]
		private EventChannel _doubleTapEvent;

		[SerializeField]
		private BoolVariable _runPaused;

		private GestureInputType _queuedInput;

		private float _queuedInputTimer;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SyboInput_OnGestureInput(GestureInputType swipeDir)
		{
		}

		private void Update()
		{
		}
	}
}
