using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	public class BoolVariableChangeListener : MonoBehaviour
	{
		[SerializeField]
		private BoolVariable _variable;

		[SerializeField]
		private bool _triggerOnEnable;

		[SerializeField]
		private UnityEventBool _onChanged;

		[SerializeField]
		private UnityEvent _onTrue;

		[SerializeField]
		private UnityEvent _onFalse;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Variable_OnChanged(bool value)
		{
		}
	}
}
