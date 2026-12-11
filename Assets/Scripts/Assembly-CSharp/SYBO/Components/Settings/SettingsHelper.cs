using System;
using System.Reflection;

namespace SYBO.Components.Settings
{
	public static class SettingsHelper
	{
		public static FieldInfo[] GetAllSerializedFieldsStatic(Type settingsType)
		{
			return null;
		}

		public static bool ShouldSerializeField(FieldInfo field)
		{
			return false;
		}
	}
}
