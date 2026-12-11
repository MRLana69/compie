using System.Runtime.Serialization;

namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class RuntimeWrappedException : Exception
{
	private object m_wrappedException;

	public object WrappedException => null;

	private RuntimeWrappedException(object thrownObject)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal RuntimeWrappedException(SerializationInfo info, StreamingContext context)
	{
	}

	internal RuntimeWrappedException()
	{
	}
}
