using System;
using System.Runtime.Serialization;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[UnityEngine.Scripting.RequiredByNativeCode]
public class UnityException : Exception
{
	public UnityException()
	{
	}

	public UnityException(string message)
	{
	}

	protected UnityException(SerializationInfo info, StreamingContext context)
	{
	}
}
