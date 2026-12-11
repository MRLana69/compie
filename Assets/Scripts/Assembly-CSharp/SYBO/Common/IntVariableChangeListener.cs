using UnityEngine;

namespace SYBO.Common
{
	public class IntVariableChangeListener : MonoBehaviour
	{
		[SerializeField]
		private IntVariable _variable;

		[SerializeField]
		private bool _triggerOnEnable;

		[SerializeField]
		private UnityEventInt _onChanged;

		public IntVariable Variable
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Variable_OnChanged(int value)
		{
		}
	}
}
