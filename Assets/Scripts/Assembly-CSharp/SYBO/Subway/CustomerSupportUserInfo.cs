using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SYBO.Subway
{
	public class CustomerSupportUserInfo
	{
		private static StringBuilder _builder;

		private static int _indent;

		private const string parameterFormat = "{0}={1}";

		public static Task<string> GetQueryParametersString()
		{
			return null;
		}

		private static Task<List<string>> GetQueryParameters()
		{
			return null;
		}

		private static void AddParameter(string parameterId, string parameterValue, List<string> result)
		{
		}

		public static Task<string> Build()
		{
			return null;
		}

		private static void Breakline()
		{
		}

		private static void Append(string data)
		{
		}

		private static void AddIndent()
		{
		}

		private static void RemoveIndent()
		{
		}
	}
}
