using System;

namespace UnityEngine.Rendering;

public struct RenderTargetIdentifier(Texture tex) : IEquatable<RenderTargetIdentifier>
{
	private BuiltinRenderTextureType m_Type = BuiltinRenderTextureType.None;

	private int m_NameID = 0;

	private int m_InstanceID = 0;

	private IntPtr m_BufferPointer = (IntPtr)0;

	private int m_MipLevel = 0;

	private CubemapFace m_CubeFace = CubemapFace.PositiveX;

	private int m_DepthSlice = 0;

	public static implicit operator RenderTargetIdentifier(Texture tex)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public bool Equals(RenderTargetIdentifier rhs)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
