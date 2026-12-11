using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class MeshFilter : Component
{
	public Mesh sharedMesh
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Mesh mesh
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void DontStripMeshFilter()
	{
	}
}
