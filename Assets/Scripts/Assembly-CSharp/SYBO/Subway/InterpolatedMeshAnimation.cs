using UnityEngine;

namespace SYBO.Subway
{
	public class InterpolatedMeshAnimation : MonoBehaviour
	{
		[SerializeField]
		private Mesh[] _frames;

		[SerializeField]
		private float[] _secondsPerFrame;

		[SerializeField]
		private MeshFilter _filter;

		[SerializeField]
		private MeshRenderer _renderer;

		private float _currentTime;

		private int _currentFrame;

		private Material _material;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
