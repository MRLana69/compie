using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Kiloo.Common.HTTP
{
	public class Headers : IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		private readonly Dictionary<string, List<string>> _headers;

		private string _contentType;

		private ContentType _parsedContentType;

		private static readonly string[] _niceNameExceptions;

		// C# has no syntax for parameterized property 'Item'.
		public string get_Item(string name)
		{
			return null;
		}

		public void set_Item(string name, string value)
		{
		}

		public int Count => 0;

		public ContentType contentType => null;

		public bool Contains(string name)
		{
			return false;
		}

		public void Clear()
		{
		}

		public void Remove(string name)
		{
		}

		public Headers Add(KeyValuePair<string, string> header)
		{
			return null;
		}

		public Headers Add(string name, object value)
		{
			return null;
		}

		public Headers AddAll(IEnumerable<KeyValuePair<string, string>> headers)
		{
			return null;
		}

		public string Get(string name)
		{
			return null;
		}

		public string Get(string name, string defaultValue)
		{
			return null;
		}

		public DateTime Get(string name, DateTime defaultValue, bool allowDeltaTimeSeconds = false)
		{
			return default;
		}

		public DateTime? Get(string name, DateTime? defaultValue, bool allowDeltaTimeSeconds = false)
		{
			return null;
		}

		public long Get(string name, long defaultValue)
		{
			return 0L;
		}

		public IEnumerable<string> GetAll(string name)
		{
			return null;
		}

		public Headers Set(string name, object value)
		{
			return null;
		}

		public Headers SetAll(IEnumerable<KeyValuePair<string, string>> headers)
		{
			return null;
		}

		public Headers SetAll(string name, IEnumerable<string> values)
		{
			return null;
		}

		public Headers SetAll(Dictionary<string, List<string>> headers)
		{
			return null;
		}

		public void ReadFrom(BinaryReader reader)
		{
		}

		public void WriteTo(BinaryWriter writer)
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

		private static bool IsNameNice(string name)
		{
			return false;
		}

		private static string NicifyName(string name)
		{
			return null;
		}

		private string ConvertValue(object value)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public Dictionary<string, List<string>> GetInternalDictionary()
		{
			return null;
		}
	}
}
