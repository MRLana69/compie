using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class DeferredPaymentsData
	{
		public Dictionary<string, DateTime> Entries;

		public void Add(string id)
		{
		}

		public void ClearExpired()
		{
		}

		public void Remove(string id)
		{
		}

		public bool Has(string id)
		{
			return false;
		}
	}
}
