using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public sealed class ReflectionTypeLoadException : SystemException, ISerializable
{
	private Type[] _classes;

	private Exception[] _exceptions;

	private ReflectionTypeLoadException()
	{
	}

	public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions)
	{
	}

	internal ReflectionTypeLoadException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
