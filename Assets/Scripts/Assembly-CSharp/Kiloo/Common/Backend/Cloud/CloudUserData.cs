using System.Collections;
using System.Collections.Generic;

namespace Kiloo.Common.Backend.Cloud
{
	public class CloudUserData : ICloudUserData, IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		private readonly IDictionary<string, string> _dict;

		// C# has no syntax for parameterized property 'Item'.
		public string get_Item(string key)
		{
			return null;
		}

		public CloudUserData()
		{
		}

		public CloudUserData(IDictionary<string, string> dict)
		{
		}

		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add(string key, string value)
		{
		}
	}
}
