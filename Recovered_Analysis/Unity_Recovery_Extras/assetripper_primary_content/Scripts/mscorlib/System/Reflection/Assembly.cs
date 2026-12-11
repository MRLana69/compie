using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Policy;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly
{
	internal class ResolveEventHolder
	{
	}

	internal IntPtr _mono_assembly;

	private ResolveEventHolder resolve_event_holder;

	private object _evidence;

	private object _minimum;

	private object _optional;

	private object _refuse;

	private object _granted;

	private object _denied;

	private bool fromByteArray;

	private string assemblyName;

	public virtual string CodeBase => null;

	public virtual string FullName => null;

	[MonoTODO]
	public bool IsFullyTrusted => false;

	protected Assembly()
	{
	}

	private string get_code_base(bool escaped)
	{
		return null;
	}

	private string get_fullname()
	{
		return null;
	}

	internal static string GetAotId()
	{
		return null;
	}

	private string GetCodeBase(bool escaped)
	{
		return null;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public virtual object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module)
	{
		size = default;
		module = null;
		return (IntPtr)0;
	}

	internal virtual Type[] GetTypes(bool exportedOnly)
	{
		return null;
	}

	public virtual Type[] GetTypes()
	{
		return null;
	}

	public virtual Type GetType(string name, bool throwOnError)
	{
		return null;
	}

	public virtual Type GetType(string name)
	{
		return null;
	}

	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public virtual AssemblyName GetName(bool copiedName)
	{
		return null;
	}

	public virtual AssemblyName GetName()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static Assembly GetAssembly(Type type)
	{
		return null;
	}

	public static Assembly Load(string assemblyString)
	{
		return null;
	}

	[Obsolete]
	public static Assembly LoadWithPartialName(string partialName)
	{
		return null;
	}

	private static Assembly load_with_partial_name(string name, Evidence e)
	{
		return null;
	}

	[Obsolete]
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence)
	{
		return null;
	}

	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior)
	{
		return null;
	}

	internal virtual Module[] GetModulesInternal()
	{
		return null;
	}

	public static Assembly GetExecutingAssembly()
	{
		return null;
	}

	public static Assembly GetCallingAssembly()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	private static Exception CreateNIE()
	{
		return null;
	}

	public virtual Type GetType(string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public virtual Module GetModule(string name)
	{
		return null;
	}

	public virtual Module[] GetModules(bool getResourceModules)
	{
		return null;
	}

	public static bool operator ==(Assembly left, Assembly right)
	{
		return false;
	}

	public static bool operator !=(Assembly left, Assembly right)
	{
		return false;
	}
}
