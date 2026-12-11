using System.Runtime.Serialization;
using System.Security.Policy;
using System.Threading;

namespace System.Reflection;

internal abstract class RuntimeAssembly : Assembly
{
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark)
	{
		return null;
	}

	internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark)
	{
		return null;
	}

	public override AssemblyName GetName(bool copiedName)
	{
		return null;
	}
}
