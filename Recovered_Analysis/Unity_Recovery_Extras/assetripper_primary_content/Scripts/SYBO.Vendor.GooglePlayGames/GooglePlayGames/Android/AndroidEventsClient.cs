using GooglePlayGames.BasicApi.Events;
using UnityEngine;

namespace GooglePlayGames.Android;

internal class AndroidEventsClient : IEventsClient
{
	private AndroidJavaObject mEventsClient;

	public AndroidEventsClient(AndroidJavaObject account)
	{
	}
}
