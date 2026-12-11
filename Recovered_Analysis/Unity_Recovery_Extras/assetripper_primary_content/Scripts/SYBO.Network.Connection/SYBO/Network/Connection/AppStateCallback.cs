using System;
using UnityEngine;

namespace SYBO.Network.Connection;

public class AppStateCallback : MonoBehaviour
{
	public Action<bool> OnAppPaused;

	public Action OnAppQuit;

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	private void OnApplicationQuit()
	{
	}
}
