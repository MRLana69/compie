using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Kiloo.Common.Serialization.Parsing
{
	public static class ConversionHelper
	{
		[Pure]
		public static string ValueAsString(object value, IFormatProvider formatProvider)
		{
			return null;
		}

		[Pure]
		public static IDictionary ValueAsDictionary(object obj, KilooSerializerMapping mapping)
		{
			return null;
		}

		[Pure]
		public static IEnumerable<KeyValuePair<string, object>> ValueAsKeyValuePairs([NotNull] object obj, KilooSerializerMapping mapping)
		{
			return null;
		}

		private static object GetDefault(Type type)
		{
			return null;
		}
	}
}
