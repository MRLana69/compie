namespace SYBO.Tower;

public static class DefaultTowerSettingsPlatform
{
	public enum Kind
	{
		Default = 0,
		Android = 1,
		IOS = 2,
		Standalone = 3
	}

	public static Kind Current => Kind.Default;

	public static string ToString(Kind kind)
	{
		return null;
	}
}
