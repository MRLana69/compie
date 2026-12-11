using UnityEngine;

namespace SYBO.Common
{
	public class FloatVariableChangeListener : MonoBehaviour
	{
		[SerializeField]
		private FloatVariable _variable;

		[SerializeField]
		private bool _triggerOnEnable;

		[SerializeField]
		private UnityEventFloat _onChanged;

		public FloatVariable Variable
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

		private void Variable_OnChanged(float value)
		{
		}
	}
}
