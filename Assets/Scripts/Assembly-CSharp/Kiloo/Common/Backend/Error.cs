using System;
using System.Collections.Generic;

namespace Kiloo.Common.Backend
{
	[Serializable]
	public class Error
	{
		public string category;

		public int code;

		public string message;

		public string exception;

		public Dictionary<string, string> info;

		public override string ToString()
		{
			return null;
		}

		public ErrorCategory GetErrorCategory()
		{
			return ErrorCategory.Unknown;
		}

		public static ErrorCategory GetErrorCategory(string category)
		{
			return ErrorCategory.Unknown;
		}
	}
}
