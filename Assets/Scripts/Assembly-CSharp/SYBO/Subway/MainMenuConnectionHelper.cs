using UnityEngine;

namespace SYBO.Subway
{
	public class MainMenuConnectionHelper : MonoBehaviour
	{
		private const string ConnectionError = "connectionError";

		private const string CheckSettings = "checkSettings";

		[SerializeField]
		private float _offlineTimeThreshold;

		private float _offlineTime;

		private bool _lastConnectedStatus;

		private bool _hasNotifiedOffline;

		private void Update()
		{
		}
	}
}
