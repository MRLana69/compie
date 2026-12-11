using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SYBO.Components.Json.Internal
{
	public class JsonParser
	{
		protected enum Token
		{
			None = 0,
			CurlyOpen = 1,
			CurlyClose = 2,
			SquaredOpen = 3,
			SquaredClose = 4,
			Colon = 5,
			Comma = 6,
			String = 7,
			Number = 8,
			True = 9,
			False = 10,
			Null = 11
		}

		private const int ParseErrorContextSize = 40;

		public static int BuilderCapacity;

		[ThreadStatic]
		protected static int _lastErrorIndex;

		[ThreadStatic]
		protected static string _lastDecode;

		[ThreadStatic]
		private static int _indentation;

		[ThreadStatic]
		private static List<string> _indentations;

		[ThreadStatic]
		private static StringBuilder _stringParsingBuffer;

		private static HashSet<char> _possibleNumberChars;

		[ThreadStatic]
		public static StringCache _stringCache;

		[ThreadStatic]
		public static StringCacheCharTokenBuilder _stringCacheConverter;

		private static JsonList EmptyList;

		private static JsonDict EmptyDict;

		public static T Deserialize<T>(string json, JsonContext context = null)
		{
			return default;
		}

		public static object Deserialize(string json, Type type, JsonContext context = null)
		{
			return null;
		}

		public static string Serialize<T>(T obj, JsonContext context = null)
		{
			return null;
		}

		public static string Serialize(object obj, Type type, JsonContext context = null)
		{
			return null;
		}

		public static object DeserializeDom(string json)
		{
			return null;
		}

		public static string SerializeDom(object json, JsonContext context)
		{
			return null;
		}

		public static bool LastDecodeSuccessful()
		{
			return false;
		}

		public static int GetLastErrorIndex()
		{
			return 0;
		}

		public static string GetLastErrorSnippet()
		{
			return null;
		}

		protected static JsonDict ParseObject(string json, ref int index)
		{
			return null;
		}

		protected static JsonList ParseArray(string json, ref int index)
		{
			return null;
		}

		protected static object ParseValue(string json, ref int index, ref bool success)
		{
			return null;
		}

		protected static string ParseString(string json, ref int index)
		{
			return null;
		}

		protected static string ParseStringInternal(string json, ref int index)
		{
			return null;
		}

		private static char ReadHex(string json, ref int index)
		{
			return '\0';
		}

		private static int HexToInt(char ch)
		{
			return 0;
		}

		public static void RegisterCommonString(string value)
		{
		}

		protected static object ParseNumber(string json, ref int index)
		{
			return null;
		}

		private static object ParseHex(string hexString)
		{
			return null;
		}

		protected static int GetLastIndexOfNumber(string json, int index, ref bool isDouble)
		{
			return 0;
		}

		protected static void EatWhitespace(string json, ref int index)
		{
		}

		protected static Token LookAhead(string json, int index)
		{
			return Token.None;
		}

		protected static Token NextToken(string json, ref int index)
		{
			return Token.None;
		}

		protected static bool SerializeObject(IDictionary dict, StringBuilder builder, JsonContext context)
		{
			return false;
		}

		private static IDictionaryEnumerator SetupDictionaryEnumerator(IDictionary dict)
		{
			return null;
		}

		protected static string GetIndentationString()
		{
			return null;
		}

		protected static bool SerializeArray(Array anArray, StringBuilder builder, JsonContext context)
		{
			return false;
		}

		protected static bool SerializeArray(IList anArray, StringBuilder builder, JsonContext context)
		{
			return false;
		}

		protected static bool SerializeValue(object value, StringBuilder builder, JsonContext context)
		{
			return false;
		}

		protected static void SerializeString(string aString, StringBuilder builder)
		{
		}

		protected static void SerializeNumber(double number, StringBuilder builder)
		{
		}

		protected static void AppendIndentation(StringBuilder builder, JsonContext context)
		{
		}
	}
}
