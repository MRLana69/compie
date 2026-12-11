using System.IO;
using System.Text;
using UnityEngine.Bindings;

namespace UnityEngine;

internal class UnityLogWriter : TextWriter
{
	public override Encoding Encoding => null;

	[UnityEngine.ThreadAndSerializationSafe]
	public static void WriteStringToUnityLog(string s)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void WriteStringToUnityLogImpl(string s)
	{
	}

	public static void Init()
	{
	}

	public override void Write(char value)
	{
	}

	public override void Write(string s)
	{
	}

	public override void Write(char[] buffer, int index, int count)
	{
	}
}
