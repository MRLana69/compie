using UnityEngine;

namespace SYBO.Common
{
	public class MeshFlipBook : MonoBehaviour
	{
		[SerializeField]
		private MeshFilter _targetMeshFilter;

		[SerializeField]
		private Mesh[] _meshes;

		[SerializeField]
		private float _loopDuration;

		[SerializeField]
		private WrapMode _wrapMode;

		[SerializeField]
		private bool _animate;

		[SerializeField]
		private float _animTime;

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

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
