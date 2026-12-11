using System.Collections;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Serialization.Parsing
{
	public static class KilooJson
	{
		private sealed class Parser
		{
			private enum TOKEN
			{
				NONE = 0,
				CURLY_OPEN = 1,
				CURLY_CLOSE = 2,
				SQUARED_OPEN = 3,
				SQUARED_CLOSE = 4,
				COLON = 5,
				COMMA = 6,
				STRING = 7,
				NUMBER = 8,
				TRUE = 9,
				FALSE = 10,
				NULL = 11
			}

			private const string WHITE_SPACE = " \t\n\r";

			private const string WORD_BREAK = " \t\n\r{}[],:\"";

			private readonly TextReader _json;

			private readonly bool _ignoreCase;

			private char PeekChar => '\0';

			private char NextChar => '\0';

			private string NextWord => null;

			private TOKEN NextToken => TOKEN.NONE;

			private Parser(TextReader reader, bool ignoreCase)
			{
			}

			public static object Parse(TextReader reader, bool ignoreCase)
			{
				return null;
			}

			private Dictionary<string, object> ParseObject()
			{
				return null;
			}

			private List<object> ParseArray()
			{
				return null;
			}

			private object ParseValue()
			{
				return null;
			}

			private object ParseByToken(TOKEN token)
			{
				return null;
			}

			private string ParseString()
			{
				return null;
			}

			private object ParseNumber()
			{
				return null;
			}

			private void EatWhitespace()
			{
			}
		}

		private sealed class Serializer
		{
			private readonly TextWriter _writer;

			private readonly bool _indent;

			private readonly KilooSerializerMapping _mapping;

			private int currentIndentation;

			private const char INDENT_CHAR = ' ';

			private const string NEWLINE = "\n";

			private const int INDENT_STEP = 2;

			private Serializer(TextWriter writer, bool indent, KilooSerializerMapping mapping)
			{
			}

			public static void Serialize(object obj, TextWriter writer, bool indent, KilooSerializerMapping mapping)
			{
			}

			private void SerializeValue(object value)
			{
			}

			private void SerializeObject(IEnumerable<KeyValuePair<string, object>> properties)
			{
			}

			private void SerializeArray(IEnumerable anArray)
			{
			}

			private void SerializeString(string str)
			{
			}
		}

		public static object Deserialize([NotNull] TextReader reader, bool ignoreCase = false)
		{
			return null;
		}

		public static object Deserialize(string json, bool ignoreCase = false)
		{
			return null;
		}

		public static void Serialize(object obj, TextWriter writer, KilooSerializerMapping mapping, bool indent = false)
		{
		}

		public static string Serialize(object obj, KilooSerializerMapping mapping, bool indent = false)
		{
			return null;
		}
	}
}
