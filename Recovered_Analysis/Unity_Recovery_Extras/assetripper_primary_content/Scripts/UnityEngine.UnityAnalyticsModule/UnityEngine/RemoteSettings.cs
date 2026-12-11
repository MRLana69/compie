using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

public static class RemoteSettings
{
	public delegate void UpdatedEventHandler();

	[CompilerGenerated]
	private static UpdatedEventHandler Updated;

	[CompilerGenerated]
	private static Action BeforeFetchFromServer;

	[CompilerGenerated]
	private static Action<bool, bool, int> Completed;

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void RemoteSettingsUpdated(bool wasLastUpdatedFromServer)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void RemoteSettingsBeforeFetchFromServer()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void RemoteSettingsUpdateCompleted(bool wasLastUpdatedFromServer, bool settingsChanged, int response)
	{
	}
}
