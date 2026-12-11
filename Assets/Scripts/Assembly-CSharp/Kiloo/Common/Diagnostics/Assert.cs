using System;
using UnityEngine;

namespace Kiloo.Common.Diagnostics
{
	public static class Assert
	{
		public class AssertFailedException : Exception
		{
		}

		private static void FailAssert()
		{
		}

		public static void IsNotNull(object obj, string paramName, UnityEngine.Object context)
		{
		}

		public static void IsNotNull(object obj, string paramName)
		{
		}

		public static void IsTrue(bool condition, string message, UnityEngine.Object context)
		{
		}

		public static void IsFalse(bool condition, string message, UnityEngine.Object context)
		{
		}

		public static void IsTrue(bool condition)
		{
		}

		public static void IsFalse(bool condition)
		{
		}

		public static void IsTrue(bool condition, string message)
		{
		}

		public static void IsFalse(bool condition, string message)
		{
		}
	}
}
