using System;

namespace UnityEngine.Purchasing.Interfaces;

internal interface IBillingClientStateListener
{
	void RegisterOnConnected(Action onConnected);

	void RegisterOnDisconnected(Action onDisconnected);
}
