using UnityEngine.Scripting;

namespace SYBO.Core.Settings;

public abstract class SettingsBaseAttribute : PreserveAttribute
{
	public readonly string ID;

	public SettingsBaseAttribute(string id = null)
	{
	}
}
