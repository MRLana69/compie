using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class MeshAnimation : MonoBehaviour
	{
		private const float MIN_DURATION = 0.01f;

		[SerializeField]
		private MeshFilter _meshFilter;

		[SerializeField]
		private List<Mesh> _meshes;

		[SerializeField]
		private float _durationMin;

		[SerializeField]
		private float _durationMax;

		[SerializeField]
		private float _startDelay;

		[SerializeField]
		private bool _looping;

		[SerializeField]
		private bool _randomStart;

		[SerializeField]
		private UnityEvent _onEnded;

		[SerializeField]
		private List<Material> _materials;

		private WaitForSeconds _wait;

		private int _index;

		private MeshRenderer _renderer;

		public void OnEnable()
		{
		}

		public void OnDisable()
		{
		}

		private IEnumerator Animate(float delay)
		{
			return null;
		}
	}
}
