using UnityEngine;

namespace SYBO.Common.Components
{
	public class InstantiatePrefabComponent : MonoBehaviour
	{
		[SerializeField]
		private GameObject _parent;

		[SerializeField]
		private GameObject _prefab;

		[SerializeField]
		private Vector3 _prefabLocalPosition;

		[SerializeField]
		private bool _willInstantiateOnAwake;

		private GameObject _prefabInstance;

		protected void Awake()
		{
		}

		public virtual GameObject InstantiatePrefab()
		{
			return null;
		}
	}
}
