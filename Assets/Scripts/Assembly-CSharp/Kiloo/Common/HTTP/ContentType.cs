using System.Collections.Generic;

namespace Kiloo.Common.HTTP
{
	public class ContentType
	{
		public readonly string type;

		public readonly string subType;

		private readonly IDictionary<string, string> _parameters;

		public IEnumerable<KeyValuePair<string, string>> parameters => null;

		public ContentType(string type, string subType, IDictionary<string, string> parameters)
		{
		}

		public string GetParameter(string name)
		{
			return null;
		}
	}
}
