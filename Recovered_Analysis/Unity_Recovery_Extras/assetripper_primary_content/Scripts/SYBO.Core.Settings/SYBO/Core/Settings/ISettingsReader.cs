namespace SYBO.Core.Settings;

public interface ISettingsReader
{
	T ReadSafe<T>() where T : class;

	bool HasContainer<T>() where T : class;
}
