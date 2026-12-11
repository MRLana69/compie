using System.Runtime.InteropServices;
using SYBO.HTTP;

namespace SYBO.Auth.Meta;

[StructLayout((LayoutKind)0, Size = 1)]
public struct AuthJsonHttpSerializer : IHttpRequesterSerializer, IHttpRequesterDeserializer
{
	public static AuthJsonHttpSerializer Instance;

	string IHttpRequesterSerializer.Serialize<T>(T value)
	{
		return null;
	}

	T IHttpRequesterDeserializer.Deserialize<T>(string value)
	{
		return default;
	}
}
