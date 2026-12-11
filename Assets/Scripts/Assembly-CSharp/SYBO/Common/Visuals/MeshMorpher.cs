using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class MeshMorpher : MonoBehaviour
	{
		private enum AnimationType
		{
			Auto = 0,
			Manual = 1
		}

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
		private AnimationType _animationType;

		[SerializeField]
		private float _animTime;

		[SerializeField]
		private DeviceInfo.PerformanceLevel _minPerformanceLevel;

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

		private void Initialize()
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
