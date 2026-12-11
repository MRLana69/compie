using UnityEngine;

namespace Nrjwolf.Tools.AndroidEasyAlerts;

public class JavaMessageHandler : AndroidJavaProxy
{
	private JavaMessageHandler()
		: base((string)null)
	{
	}

	public void onButtonClicked(string buttonId)
	{
	}

	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
	}
}
