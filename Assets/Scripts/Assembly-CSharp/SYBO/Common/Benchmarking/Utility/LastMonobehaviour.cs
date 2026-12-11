using System;
using System.Collections;
using SYBO.Common.Utility;
using UnityEngine;

namespace SYBO.Common.Benchmarking.Utility
{
	public class LastMonobehaviour : SubscribableMonobehaviour
	{
		public Action OnYieldFixedUpdate;

		private YieldInstruction _fixedUpdateYield;

		private void Awake()
		{
		}

		private IEnumerator FixedUpdateCoroutine()
		{
			return null;
		}
	}
}
