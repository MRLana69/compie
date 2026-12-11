using UnityEngine;

namespace SYBO.Components.Pooling
{
	public class PreRuntimePoolItem : MonoBehaviour
	{
		public string poolName;

		public string prefabName;

		public bool despawnOnStart;

		public bool doNotReparent;

		private void Start()
		{
		}
	}
}
