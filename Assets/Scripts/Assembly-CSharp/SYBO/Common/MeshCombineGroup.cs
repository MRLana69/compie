using UnityEngine;

namespace SYBO.Common
{
	public class MeshCombineGroup : MonoBehaviour
	{
		[SerializeField]
		private Material _material;

		[SerializeField]
		private MeshFilter _filter;

		[SerializeField]
		private MeshRenderer _renderer;

		[SerializeField]
		private MeshRenderer[] _renderers;

		private Mesh _mesh;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
