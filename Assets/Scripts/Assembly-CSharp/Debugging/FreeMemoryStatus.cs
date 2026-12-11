using UnityEngine;

namespace Debugging
{
	public class FreeMemoryStatus : MonoBehaviour
	{
		public float UpdateInterval;

		private UILabel _label;

		private float _timeleft;

		private static FreeMemoryStatus _instance;

		private GameObject _prefabInstanceRoot;

		public static FreeMemoryStatus Instance => null;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public static FreeMemoryStatus Create(GameObject anchor)
		{
			return null;
		}

		public void ToggleVisible(bool visible)
		{
		}
	}
}
