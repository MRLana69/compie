using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class BackgroundObject : MonoBehaviour
	{
		[SerializeField]
		private bool _alwaysVisible;

		[SerializeField]
		private bool _movable;

		private MoveGameObject _moveGameObject;

		private Transform _transform;

		private Renderer[] _renderers;

		private List<MeshRenderer> _meshRenderers;

		private List<ParticleSystemRenderer> _particleSystemRenderers;

		private List<Material> _materialInstances;

		public bool AlwaysVisible => false;

		public bool Movable => false;

		public Renderer[] Renderers => null;

		public List<MeshRenderer> MeshRenderers => null;

		public List<ParticleSystemRenderer> ParticleSystemRenderers => null;

		private void Awake()
		{
		}

		public void Initialize(BackgroundLayer layer, Transform parent, Vector3 localPosition)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
