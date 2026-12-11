namespace SYBO.Core.Settings;

public interface ISettingsMergable<T>
{
	void MergeSettings(T other);
}
