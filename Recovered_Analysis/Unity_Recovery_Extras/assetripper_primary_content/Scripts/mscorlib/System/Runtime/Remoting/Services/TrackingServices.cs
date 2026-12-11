using System.Collections;

namespace System.Runtime.Remoting.Services;

public class TrackingServices
{
	private static ArrayList _handlers;

	internal static void NotifyMarshaledObject(object obj, ObjRef or)
	{
	}

	internal static void NotifyUnmarshaledObject(object obj, ObjRef or)
	{
	}

	internal static void NotifyDisconnectedObject(object obj)
	{
	}
}
