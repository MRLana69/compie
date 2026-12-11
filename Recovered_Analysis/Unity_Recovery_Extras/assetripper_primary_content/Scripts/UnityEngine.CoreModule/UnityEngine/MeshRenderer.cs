using UnityEngine.Scripting;

namespace UnityEngine;

public class MeshRenderer : Renderer
{
	public Mesh additionalVertexStreams
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Mesh enlightenVertexStream
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int subMeshStartIndex => 0;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void DontStripMeshRenderer()
	{
	}
}
