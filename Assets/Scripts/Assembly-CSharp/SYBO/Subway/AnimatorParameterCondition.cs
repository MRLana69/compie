using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class AnimatorParameterCondition
	{
		public enum AnimatorConditionMode
		{
			If = 0,
			IfNot = 1,
			Greater = 2,
			Less = 3,
			Equals = 4,
			NotEqual = 5
		}

		[SerializeField]
		private string _parameterName;

		[SerializeField]
		private AnimatorConditionMode _condition;

		[SerializeField]
		private float _value;

		public bool IsTrue(Animator animator)
		{
			return false;
		}

		private bool TestCondition(float parameterValue)
		{
			return false;
		}

		private bool TestCondition(bool parameterValue)
		{
			return false;
		}
	}
}
