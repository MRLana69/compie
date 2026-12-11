using System.IO;
using Newtonsoft.Json;

namespace SYBO.Core.Settings;

public class SettingsSerializerNewtonsoftJson : ISettingsSerializer
{
	private readonly JsonSerializer _serializer;

	public T Deserialize<T>(Stream stream)
	{
		return default;
	}
}
