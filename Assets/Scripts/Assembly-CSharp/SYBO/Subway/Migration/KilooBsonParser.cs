using System;
using System.Collections.Generic;
using System.IO;
using SYBO.Components.Json;

namespace SYBO.Subway.Migration
{
	public static class KilooBsonParser
	{
		private class Reader
		{
			private BinaryReader _r;

			private int _p;

			public int Position => 0;

			public Reader(BinaryReader r)
			{
			}

			public byte ReadByte()
			{
				return 0;
			}

			public int ReadInt32()
			{
				return 0;
			}

			public long ReadInt64()
			{
				return 0L;
			}

			public ulong ReadUInt64()
			{
				return 0uL;
			}

			public double ReadDouble()
			{
				return 0.0;
			}

			public decimal ReadDecimal()
			{
				return 0m;
			}

			public byte[] ReadBytes(int n)
			{
				return null;
			}
		}

		private static readonly DateTime epoch;

		public static JsonDict Parse(BinaryReader r)
		{
			return null;
		}

		private static JsonDict ReadDocument(Reader r)
		{
			return null;
		}

		private static KeyValuePair<string, object> ReadElement(Reader r)
		{
			return default;
		}

		private static object ReadBinary(Reader r)
		{
			return null;
		}

		private static string ReadDatetime(Reader r)
		{
			return null;
		}

		private static JsonList ReadArray(Reader r)
		{
			return null;
		}

		private static string ReadString(Reader r)
		{
			return null;
		}

		private static string ReadNullTerminatedString(Reader r)
		{
			return null;
		}
	}
}
