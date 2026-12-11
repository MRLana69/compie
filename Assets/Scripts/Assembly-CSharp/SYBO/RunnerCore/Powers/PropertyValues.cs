using System.Collections.Generic;

namespace SYBO.RunnerCore.Powers
{
	public class PropertyValues
	{
		private struct ValueEntry
		{
			public int PropertyInstanceId;

			public PropertyValue[] OwnerPropertyCollection;

			public float Value;
		}

		private List<ValueEntry> _values;

		public PropertyValues Parent { get; set; }

		public void AddValue(PropertyValue[] owner, PropertyValue value)
		{
		}

		public void RemoveAllFromOwner(PropertyValue[] owner)
		{
		}

		public float GetPropertySum(PropertyType name)
		{
			return 0f;
		}

		public bool HasProperty(PropertyType name)
		{
			return false;
		}

		public float GetPropertySumOrDefault(PropertyType name, float defaultValue)
		{
			return 0f;
		}
	}
}
