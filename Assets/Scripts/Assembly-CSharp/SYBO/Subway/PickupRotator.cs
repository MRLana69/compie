using UnityEngine;

namespace SYBO.Subway
{
	public class PickupRotator : MonoBehaviour
	{
		[SerializeField]
		private float _rotationSpeed;

		[SerializeField]
		private float _rotationOffset;

		[SerializeField]
		private bool _useVisibilityCheck;

		protected Transform _modelTransform;

		protected Renderer _modelRenderer;

		private Vector3 _localEuler;

		public float SpawnZ { get; set; }

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
