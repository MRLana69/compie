using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	public class BoolConditionalExpression : MonoBehaviour
	{
		[SerializeField]
		private BoolVariable _variable;

		[SerializeField]
		private UnityEvent _onTrue;

		[SerializeField]
		private UnityEvent _onFalse;

		public void Evaluate()
		{
		}
	}
}
