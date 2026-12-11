namespace System.Xml;

internal static class BinaryCompatibility
{
	private static bool _targetsAtLeast_Desktop_V4_5_2;

	internal static bool TargetsAtLeast_Desktop_V4_5_2 => false;

	private static bool RunningOnCheck(string propertyName)
	{
		return false;
	}
}
