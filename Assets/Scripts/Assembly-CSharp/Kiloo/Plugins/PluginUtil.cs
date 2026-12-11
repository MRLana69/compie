using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kiloo.Plugins
{
	public static class PluginUtil
	{
		private struct Handler
		{
			public object context;

			public Delegate handler;
		}

		private static int _nextTicket;

		private static readonly Dictionary<int, Handler> _sharedHandlerStore;

		public static int GetNextTicket()
		{
			return 0;
		}

		public static int CheckInHandler(Delegate handler, object context)
		{
			return 0;
		}

		public static Delegate CheckOutHandler(int ticket)
		{
			return null;
		}

		public static IEnumerable<int> RemoveHandlers(object context)
		{
			return null;
		}

		public static void RemoveAllHandlers()
		{
		}

		public static T CreateBridgeObject<T>(string name = null, bool dontDestroyOnLoad = true) where T : MonoBehaviour
		{
			return null;
		}
	}
}
