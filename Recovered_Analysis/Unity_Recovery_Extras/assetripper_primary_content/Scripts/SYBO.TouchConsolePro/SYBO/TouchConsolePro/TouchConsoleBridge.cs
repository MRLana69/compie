using System;
using System.Collections.Generic;
using SYBO.Singletons;
using UnityEngine.Scripting;

namespace SYBO.TouchConsolePro;

[Preserve]
public class TouchConsoleBridge : Singleton<TouchConsoleBridge>
{
	private static Func<IEnumerable<KeyValuePair<string, string>>> _gameInfoProvider;

	public static Func<IEnumerable<KeyValuePair<string, string>>> GameInfoProvider
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static bool IsConsoleVisible => false;

	public override void Initialize()
	{
	}

	public override void InitializeForEditor()
	{
	}
}
