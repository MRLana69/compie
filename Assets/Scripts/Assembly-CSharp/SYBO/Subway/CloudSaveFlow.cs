using UnityEngine;

namespace SYBO.Subway
{
	public class CloudSaveFlow : MonoBehaviour
	{
		[SerializeField]
		private CloudSaveProviderWidget[] _widgets;

		[SerializeField]
		private GameObject[] _offlineElements;

		[SerializeField]
		private GameObject[] _onlineElements;

		[SerializeField]
		private GameObject _facebookDisclaimer;

		public void ShowOnline()
		{
		}

		private void ShowHideElements(GameObject[] list, bool value)
		{
		}

		public void ShowOffline()
		{
		}

		public void HandleRefreshWidgets()
		{
		}

		private void RefreshWidgets()
		{
		}
	}
}
