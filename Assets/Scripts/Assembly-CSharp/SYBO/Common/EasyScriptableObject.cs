using System;

namespace SYBO.Common
{
	public class EasyScriptableObject : Attribute
	{
		public string DisplayName { get; set; }

		public string FileName { get; set; }

		public int Priority { get; set; }

		public EasyScriptableObject()
		{
		}

		public EasyScriptableObject(string displayName)
		{
		}
	}
}
