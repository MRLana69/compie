using System;

namespace Microsoft.Win32;

internal interface IRegistryApi
{
	RegistryKey OpenSubKey(RegistryKey rkey, string keyname, bool writtable);

	void Flush(RegistryKey rkey);

	void Close(RegistryKey rkey);

	object GetValue(RegistryKey rkey, string name, object default_value, RegistryValueOptions options);

	string[] GetSubKeyNames(RegistryKey rkey);

	string ToString(RegistryKey rkey);

	IntPtr GetHandle(RegistryKey key);
}
