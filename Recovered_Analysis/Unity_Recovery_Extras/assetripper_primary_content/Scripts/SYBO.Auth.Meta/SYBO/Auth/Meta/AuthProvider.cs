using System;
using UnityEngine.Scripting;
using Utf8Json;

namespace SYBO.Auth.Meta;

public struct AuthProvider(string id) : IEquatable<AuthProvider>
{
	[Preserve]
	private class AuthProviderJsonFormatter : IJsonFormatter<AuthProvider>
	{
		public void Serialize(ref JsonWriter writer, AuthProvider value, IJsonFormatterResolver formatterResolver)
		{
		}

		public AuthProvider Deserialize(ref JsonReader reader, IJsonFormatterResolver formatterResolver)
		{
			return default;
		}
	}

	public static readonly AuthProvider Facebook;

	public static readonly AuthProvider Gamecenter;

	public static readonly AuthProvider Play;

	public static readonly AuthProvider Apple;

	public static readonly AuthProvider Amazon;

	public readonly string ID = null;

	public bool Equals(AuthProvider other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public static implicit operator AuthProvider(string id)
	{
		return default;
	}

	public static implicit operator string(AuthProvider kind)
	{
		return null;
	}
}
