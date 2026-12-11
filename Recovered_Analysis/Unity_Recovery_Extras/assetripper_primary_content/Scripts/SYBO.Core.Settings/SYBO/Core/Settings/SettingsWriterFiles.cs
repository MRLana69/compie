namespace SYBO.Core.Settings;

public class SettingsWriterFiles : SettingsReaderFiles, ISettingsReadWriter, ISettingsReader
{
	public static SettingsWriterFiles Personal()
	{
		return null;
	}

	public SettingsWriterFiles(ISettingsSerializer serializer, string path)
		: base(null, null)
	{
	}
}
