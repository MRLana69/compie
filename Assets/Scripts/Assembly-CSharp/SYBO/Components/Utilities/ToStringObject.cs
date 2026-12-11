using System.Collections.Generic;

namespace SYBO.Components.Utilities
{
	public class ToStringObject
	{
		private readonly string _objectTypeName;

		private Dictionary<string, string> _members;

		private bool _isOneLine;

		public ToStringObject(object obj, bool isOneLine = true)
		{
		}

		public void AddMember(string name, object value)
		{
		}

		public string GetValueAsString(object value)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
