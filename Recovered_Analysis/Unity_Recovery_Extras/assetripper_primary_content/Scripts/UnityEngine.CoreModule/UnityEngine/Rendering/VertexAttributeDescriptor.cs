using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UnityEngine.Scripting.UsedByNativeCode]
public struct VertexAttributeDescriptor : IEquatable<VertexAttributeDescriptor>
{
	public VertexAttribute attribute { get; }

	public VertexAttributeFormat format { get; }

	public int dimension { get; }

	public int stream { get; }

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public bool Equals(VertexAttributeDescriptor other)
	{
		return false;
	}
}
