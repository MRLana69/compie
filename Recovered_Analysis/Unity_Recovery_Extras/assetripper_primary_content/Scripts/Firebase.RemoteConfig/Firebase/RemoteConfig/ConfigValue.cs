using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Firebase.RemoteConfig;

[StructLayout((LayoutKind)0, Size = 16)]
public struct ConfigValue
{
	internal static Regex booleanTruePattern;

	internal static Regex booleanFalsePattern;

	public string StringValue => null;

	internal byte[] Data { get; set; } = null;

	internal ValueSource Source { set; }

	internal ConfigValue(byte[] data, ValueSource source)
	{
	}
}
