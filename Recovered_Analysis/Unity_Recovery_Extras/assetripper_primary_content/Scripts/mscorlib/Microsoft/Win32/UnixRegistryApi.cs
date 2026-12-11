using System;

namespace Microsoft.Win32;

internal class UnixRegistryApi : IRegistryApi
{
	private static string ToUnix(string keyname)
	{
		return null;
	}

	private static bool IsWellKnownKey(string parentKeyName, string keyname)
	{
		return false;
	}

	public RegistryKey OpenSubKey(RegistryKey rkey, string keyname, bool writable)
	{
		return null;
	}

	public void Flush(RegistryKey rkey)
	{
	}

	public void Close(RegistryKey rkey)
	{
	}

	public object GetValue(RegistryKey rkey, string name, object default_value, RegistryValueOptions options)
	{
		return null;
	}

	public string[] GetSubKeyNames(RegistryKey rkey)
	{
		return null;
	}

	public string ToString(RegistryKey rkey)
	{
		return null;
	}

	private RegistryKey CreateSubKey(RegistryKey rkey, string keyname, bool writable)
	{
		return null;
	}

	private RegistryKey CreateSubKey(RegistryKey rkey, string keyname, bool writable, bool is_volatile)
	{
		return null;
	}

	public IntPtr GetHandle(RegistryKey key)
	{
		return (IntPtr)0;
	}
}
