using System;

namespace SYBO.Core.Settings;

public class SettingsPresentationAttribute : Attribute
{
	public readonly string Title;

	public readonly string Description;

	public SettingsPresentationAttribute(string title = null, string description = null)
	{
	}
}
