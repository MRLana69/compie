using UnityEngine;

namespace SYBO.Common
{
	public class VisibleIfAttribute : PropertyAttribute
	{
		public string ConditionPropertyPath { get; set; }

		public bool ReferenceBool { get; set; }

		public int[] ReferenceInt { get; set; }

		public VisibleIfAttribute(string propertyPath)
		{
		}

		public VisibleIfAttribute(string propertyPath, bool value)
		{
		}

		public VisibleIfAttribute(string propertyPath, int value)
		{
		}

		public VisibleIfAttribute(string propertyPath, int[] values)
		{
		}
	}
}
