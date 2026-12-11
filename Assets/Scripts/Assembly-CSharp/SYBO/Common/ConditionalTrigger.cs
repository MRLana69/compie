using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	public class ConditionalTrigger : MonoBehaviour
	{
		[Serializable]
		public class Trigger
		{
			public BoolVariable Variable;

			public bool Value;

			public UnityEvent Action;
		}

		[SerializeField]
		private Trigger[] _triggers;

		public void Execute()
		{
		}
	}
}
