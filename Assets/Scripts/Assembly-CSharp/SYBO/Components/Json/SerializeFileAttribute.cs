using System;

namespace SYBO.Components.Json
{
	public class SerializeFileAttribute : Attribute
	{
		public string SerializedFilename;

		public SerializeFileAttribute(string serializedFilename)
		{
		}
	}
}
