using System;

namespace SYBO.Components.Json
{
	public class JsonFileSerializer
	{
		public delegate string GetFileTextDelegate(string filename);

		public delegate void WriteFileTextDelegate(string filename, string text);

		private GetFileTextDelegate _getFileText;

		private WriteFileTextDelegate _writeFileText;

		public JsonFileSerializer(GetFileTextDelegate getFileText, WriteFileTextDelegate writeFileText)
		{
		}

		public void SerializeToMultipleFiles(Type type, object obj, string filename, JsonContext context = null)
		{
		}

		public object DeserializeFromMultipleFiles(Type type, string filename, JsonContext context = null)
		{
			return null;
		}

		private void SerializeToFile(Type type, object obj, string filename, JsonContext context)
		{
		}

		private object DeserializeFromFile(Type type, string filename, JsonContext context)
		{
			return null;
		}
	}
}
