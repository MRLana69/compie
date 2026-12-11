using System;

namespace UnityEngine;

[Flags]
public enum MeshColliderCookingOptions
{
	None = 0,
	[Obsolete]
	InflateConvexMesh = 1,
	CookForFasterSimulation = 2,
	EnableMeshCleaning = 4,
	WeldColocatedVertices = 8,
	UseFastMidphase = 0x10
}
