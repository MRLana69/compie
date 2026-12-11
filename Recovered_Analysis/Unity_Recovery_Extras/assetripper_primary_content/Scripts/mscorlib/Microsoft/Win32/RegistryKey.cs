using System;
using System.IO;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Win32;

public sealed class RegistryKey : MarshalByRefObject, IDisposable
{
	private object handle;

	private SafeRegistryHandle safe_handle;

	private object hive;

	private readonly string qname;

	private readonly bool isRemoteRoot;

	private readonly bool isWritable;

	private static readonly IRegistryApi RegistryApi;

	public string Name => null;

	[MonoTODO]
	public SafeRegistryHandle Handle => null;

	internal bool IsRoot => false;

	internal RegistryHive Hive => (RegistryHive)0;

	internal object InternalHandle => null;

	static RegistryKey()
	{
	}

	internal RegistryKey(RegistryHive hiveId)
	{
	}

	internal RegistryKey(RegistryHive hiveId, IntPtr keyHandle, bool remoteRoot)
	{
	}

	internal RegistryKey(object data, string keyName, bool writable)
	{
	}

	internal static bool IsEquals(RegistryKey a, RegistryKey b)
	{
		return false;
	}

	public void Dispose()
	{
	}

	public void Flush()
	{
	}

	public void Close()
	{
	}

	public RegistryKey OpenSubKey(string name)
	{
		return null;
	}

	public RegistryKey OpenSubKey(string name, bool writable)
	{
		return null;
	}

	public object GetValue(string name)
	{
		return null;
	}

	public object GetValue(string name, object defaultValue)
	{
		return null;
	}

	public string[] GetSubKeyNames()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	private void AssertKeyStillValid()
	{
	}

	private void AssertKeyNameLength(string name)
	{
	}

	internal static string DecodeString(byte[] data)
	{
		return null;
	}

	internal static IOException CreateMarkedForDeletionException()
	{
		return null;
	}

	private static string GetHiveName(RegistryHive hive)
	{
		return null;
	}
}
