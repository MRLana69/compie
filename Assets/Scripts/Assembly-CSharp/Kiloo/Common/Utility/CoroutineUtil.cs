using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kiloo.Common.Utility
{
	public static class CoroutineUtil
	{
		private static MonoBehaviour _coroutineRunner;

		public static Coroutine StartCoroutine(IEnumerator coroutine)
		{
			return null;
		}

		public static void StopCoroutine(IEnumerator coroutine)
		{
		}

		public static void StopCoroutine(Coroutine coroutine)
		{
		}

		public static Coroutine WaitForAll(IEnumerable<YieldInstruction> list, MonoBehaviour proxy = null)
		{
			return null;
		}

		public static Coroutine WaitForAll(params YieldInstruction[] list)
		{
			return null;
		}

		private static IEnumerator WaitForAllCoroutine(IEnumerable<YieldInstruction> list)
		{
			return null;
		}

		public static IEnumerator WaitForRealSeconds(float timeToWait)
		{
			return null;
		}

		public static IEnumerator ExecuteActionNextFrame(Action action)
		{
			return null;
		}
	}
}
