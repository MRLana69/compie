using System.Collections;
using System.Security;

namespace Microsoft.Win32;

internal class KeyHandler
{
	private static Hashtable key_to_handler;

	private static Hashtable dir_to_handler;

	public string Dir;

	private string ActualDir;

	public bool IsVolatile;

	private Hashtable values;

	private string file;

	private bool dirty;

	private static string user_store;

	private static string machine_store;

	public bool IsMarkedForDeletion => false;

	private static string UserStore => null;

	private static string MachineStore => null;

	static KeyHandler()
	{
	}

	private KeyHandler(RegistryKey rkey, string basedir)
	{
	}

	private KeyHandler(RegistryKey rkey, string basedir, bool is_volatile)
	{
	}

	public void Load()
	{
	}

	private void LoadKey(SecurityElement se)
	{
	}

	public RegistryKey Ensure(RegistryKey rkey, string extra, bool writable, bool is_volatile)
	{
		return null;
	}

	public RegistryKey Probe(RegistryKey rkey, string extra, bool writable)
	{
		return null;
	}

	private static string CombineName(RegistryKey rkey, string extra)
	{
		return null;
	}

	private static long GetSystemBootTime()
	{
		return 0L;
	}

	private static long GetRegisteredBootTime(string path)
	{
		return 0L;
	}

	private static void SaveRegisteredBootTime(string path, long btime)
	{
	}

	private static void CleanVolatileKeys()
	{
	}

	public static bool VolatileKeyExists(string dir)
	{
		return false;
	}

	public static string GetVolatileDir(string dir)
	{
		return null;
	}

	public static KeyHandler Lookup(RegistryKey rkey, bool createNonExisting)
	{
		return null;
	}

	private static string GetRootFromDir(string dir)
	{
		return null;
	}

	public static void Drop(RegistryKey rkey)
	{
	}

	public object GetValue(string name, RegistryValueOptions options)
	{
		return null;
	}

	public string[] GetSubKeyNames()
	{
		return null;
	}

	public void Flush()
	{
	}

	public bool ValueExists(string name)
	{
		return false;
	}

	~KeyHandler()
	{
	}

	private void Save()
	{
	}
}
