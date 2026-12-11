using System;
using System.Runtime.Serialization;

namespace SYBO.Components.JsonValidator
{
	[Serializable]
	public class JsonSchemaGenerationException : Exception
	{
		public JsonSchemaGenerationException()
		{
		}

		public JsonSchemaGenerationException(string message)
		{
		}

		public JsonSchemaGenerationException(string message, Exception innerException)
		{
		}

		protected JsonSchemaGenerationException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
