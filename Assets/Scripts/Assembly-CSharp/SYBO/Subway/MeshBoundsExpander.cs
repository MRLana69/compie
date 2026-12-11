using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class MeshBoundsExpander : CacheBehavior
	{
		[SerializeField]
		private MeshFilter _meshFilter;

		[SerializeField]
		private Vector3 _finalCenter;

		[SerializeField]
		private Vector3 _finalSize;

		private void Awake()
		{
		}
	}
}
