using System;
using UnityEngine.Bindings;

namespace UnityEngine;

internal class PlayerConnectionInternal : IPlayerEditorConnectionNative
{
	void IPlayerEditorConnectionNative.SendMessage(Guid messageId, byte[] data, int playerId)
	{
	}

	bool IPlayerEditorConnectionNative.TrySendMessage(Guid messageId, byte[] data, int playerId)
	{
		return false;
	}

	void IPlayerEditorConnectionNative.Poll()
	{
	}

	void IPlayerEditorConnectionNative.RegisterInternal(Guid messageId)
	{
	}

	void IPlayerEditorConnectionNative.UnregisterInternal(Guid messageId)
	{
	}

	void IPlayerEditorConnectionNative.Initialize()
	{
	}

	bool IPlayerEditorConnectionNative.IsConnected()
	{
		return false;
	}

	void IPlayerEditorConnectionNative.DisconnectAll()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool IsConnected()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Initialize()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void RegisterInternal(string messageId)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void UnregisterInternal(string messageId)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SendMessage(string messageId, byte[] data, int playerId)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool TrySendMessage(string messageId, byte[] data, int playerId)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void PollInternal()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void DisconnectAll()
	{
	}
}
