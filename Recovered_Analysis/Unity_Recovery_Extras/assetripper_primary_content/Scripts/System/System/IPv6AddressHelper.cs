using System.Collections.Generic;

namespace System;

internal static class IPv6AddressHelper
{
	internal static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId)
	{
		return null;
	}

	internal unsafe static string CreateCanonicalName(ushort* numbers)
	{
		return null;
	}

	private unsafe static KeyValuePair<int, int> FindCompressionRange(ushort* numbers)
	{
		return default;
	}

	private unsafe static bool ShouldHaveIpv4Embedded(ushort* numbers)
	{
		return false;
	}

	private unsafe static bool InternalIsValid(char* name, int start, ref int end, bool validateStrictAddress)
	{
		return false;
	}

	internal unsafe static bool IsValid(char* name, int start, ref int end)
	{
		return false;
	}

	internal unsafe static bool IsValidStrict(char* name, int start, ref int end)
	{
		return false;
	}

	internal unsafe static bool Parse(string address, ushort* numbers, int start, ref string scopeId)
	{
		return false;
	}
}
