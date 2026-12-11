namespace System.Xml.XmlConfiguration;

public sealed class XmlReaderSection
{
	internal static bool ProhibitDefaultUrlResolver => false;

	internal static bool CollapseWhiteSpaceIntoEmptyString => false;

	internal static XmlResolver CreateDefaultResolver()
	{
		return null;
	}
}
