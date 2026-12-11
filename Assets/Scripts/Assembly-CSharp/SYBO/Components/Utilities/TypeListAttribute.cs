using System;

namespace SYBO.Components.Utilities
{
	public class TypeListAttribute : Attribute
	{
		public Type[] Types { get; set; }

		public TypeListAttribute(params Type[] types)
		{
		}
	}
}
