using UnityEngine;

namespace SYBO.Common
{
	public class MeshMorpher : MonoBehaviour
	{
		[SerializeField]
		private MeshFilter _targetMeshFilter;

		[SerializeField]
		private Mesh[] _morphTargets;

		[SerializeField]
		private float _loopDuration;

		[SerializeField]
		private WrapMode _wrapMode;

		[SerializeField]
		private bool _animate;

		[SerializeField]
		private float _animTime;

		private Mesh _mesh;

		private Vector3[] _vertices;

		private Vector3[][] _morphTargetsVertices;

		public bool Animate
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Mesh[] MorphTargets => null;

		public void Reset()
		{
		}

		private void BuildMesh(int idx1, int idx2, float t)
		{
		}

		private void SetMorph(float t)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}
	}
}
