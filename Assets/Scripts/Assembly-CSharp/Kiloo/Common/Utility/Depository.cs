using System.Collections.Generic;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class Depository
	{
		private struct Deposit
		{
			public object context;

			public object deposit;
		}

		private static int _nextTicket;

		private static readonly Dictionary<int, Deposit> _sharedStore;

		public static int GetNextTicket()
		{
			return 0;
		}

		public static int CheckIn([CanBeNull] object deposit, [CanBeNull] object context)
		{
			return 0;
		}

		public static object CheckOut(int ticket)
		{
			return null;
		}

		public static IDictionary<int, object> RemoveByContext([CanBeNull] object context)
		{
			return null;
		}

		public static void RemoveAll()
		{
		}
	}
}
