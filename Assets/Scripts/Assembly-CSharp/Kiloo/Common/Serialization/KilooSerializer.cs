using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using Kiloo.Common.Utility;

namespace Kiloo.Common.Serialization
{
	public class KilooSerializer : IJsonSerializer, IBsonSerializer, ISerializer
	{
		public KilooSerializerFormat serializerFormat;

		public bool indent;

		public bool ignoreCase;

		public bool ignoreErrors;

		public KilooSerializerMapping mapping;

		public IFormatProvider formatProvider;

		private static readonly Regex _timezoneRegex;

		private const string VALID_CHARACTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_";

		public void WriteJsonValue(object value, TextWriter writer)
		{
		}

		public object ReadJsonValue(Type type, TextReader reader)
		{
			return null;
		}

		public void WriteBsonObject(object obj, BinaryWriter writer)
		{
		}

		public object ReadBsonObject(Type type, BinaryReader reader)
		{
			return null;
		}

		public void WriteObject(object value, Stream outputStream)
		{
		}

		public object ReadObject(Type type, Stream inputStream, bool allowBuffering)
		{
			return null;
		}

		[Pure]
		public object ConvertValue(Type type, object value)
		{
			return null;
		}

		[Pure]
		private object ConvertValue([NotNull] Type type, [CanBeNull] object value, [CanBeNull] string propertyName)
		{
			return null;
		}

		private DateTimeOffset ParseDateTimeOffset(string stringValue)
		{
			return default;
		}

		private static string GetDisplayValue(object value)
		{
			return null;
		}

		[Pure]
		private static object GetDefault(Type type)
		{
			return null;
		}

		[Pure]
		private object ConvertToEnum(Type type, object value)
		{
			return null;
		}

		[Pure]
		private Array ConvertToArray(Type type, [NotNull] IList jsonList)
		{
			return null;
		}

		[Pure]
		private object ConvertToCollection(Type type, [NotNull] IEnumerable enumerable)
		{
			return null;
		}

		[Pure]
		private Type GetEnumerableElementType(Type enumerableType)
		{
			return null;
		}

		[Pure]
		private object ConvertToObject(Type type, [NotNull] IDictionary properties)
		{
			return null;
		}

		private bool TryGetValueForMember(Type containingType, string memberName, [NotNull] IDictionary properties, out object value, bool useMappingOfBaseTypes)
		{
			value = null;
			return false;
		}

		private bool IsValidKey(string key)
		{
			return false;
		}

		private bool AreKeysValid(IDictionary dictionary)
		{
			return false;
		}

		private IDictionary SanitizeKeys(IDictionary dictionary)
		{
			return null;
		}

		[Pure]
		private object TryConstruct([NotNull] ConstructorInfo constructor, [NotNull] IDictionary properties)
		{
			return null;
		}

		private bool CouldBeBson(Stream inputStream)
		{
			return false;
		}
	}
}
