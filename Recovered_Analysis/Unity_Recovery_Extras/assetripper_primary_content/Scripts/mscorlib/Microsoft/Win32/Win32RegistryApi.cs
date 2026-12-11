using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.Win32;

internal class Win32RegistryApi : IRegistryApi
{
	private readonly int NativeBytesPerCharacter;

	[PreserveSig]
	private static extern int RegCloseKey(IntPtr keyHandle);

	[PreserveSig]
	private static extern int RegFlushKey(IntPtr keyHandle);

	[PreserveSig]
	private static extern int RegOpenKeyEx(IntPtr keyBase, string keyName, IntPtr reserved, int access, out IntPtr keyHandle);

	[PreserveSig]
	internal unsafe static extern int RegEnumKeyEx(IntPtr keyHandle, int dwIndex, char* lpName, ref int lpcbName, int[] lpReserved, [Out] StringBuilder lpClass, int[] lpcbClass, long[] lpftLastWriteTime);

	[PreserveSig]
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, IntPtr zero, ref int dataSize);

	[PreserveSig]
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, [Out] byte[] data, ref int dataSize);

	[PreserveSig]
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, ref int data, ref int dataSize);

	[PreserveSig]
	private static extern int RegQueryValueEx(IntPtr keyBase, string valueName, IntPtr reserved, ref RegistryValueKind type, ref long data, ref int dataSize);

	[PreserveSig]
	internal static extern int RegQueryInfoKey(IntPtr hKey, [Out] StringBuilder lpClass, int[] lpcbClass, IntPtr lpReserved_MustBeZero, ref int lpcSubKeys, int[] lpcbMaxSubKeyLen, int[] lpcbMaxClassLen, ref int lpcValues, int[] lpcbMaxValueNameLen, int[] lpcbMaxValueLen, int[] lpcbSecurityDescriptor, int[] lpftLastWriteTime);

	public IntPtr GetHandle(RegistryKey key)
	{
		return (IntPtr)0;
	}

	private static bool IsHandleValid(RegistryKey key)
	{
		return false;
	}

	public object GetValue(RegistryKey rkey, string name, object defaultValue, RegistryValueOptions options)
	{
		return null;
	}

	private int GetBinaryValue(RegistryKey rkey, string name, RegistryValueKind type, out byte[] data, int size)
	{
		data = null;
		return 0;
	}

	public int SubKeyCount(RegistryKey rkey)
	{
		return 0;
	}

	public RegistryKey OpenSubKey(RegistryKey rkey, string keyName, bool writable)
	{
		return null;
	}

	public void Flush(RegistryKey rkey)
	{
	}

	public void Close(RegistryKey rkey)
	{
	}

	public string[] GetSubKeyNames(RegistryKey rkey)
	{
		return null;
	}

	private void GenerateException(int errorCode)
	{
	}

	public string ToString(RegistryKey rkey)
	{
		return null;
	}

	internal static string CombineName(RegistryKey rkey, string localName)
	{
		return null;
	}
}
