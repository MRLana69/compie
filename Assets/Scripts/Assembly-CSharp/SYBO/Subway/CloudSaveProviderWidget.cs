using SYBO.Auth.Meta;
using SYBO.Common;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CloudSaveProviderWidget : MonoBehaviour
	{
		[SerializeField]
		private ConnectSocialProviderWidget _connectSocialProviderWidget;

		[SerializeField]
		private GameObject _defaultBackground;

		[SerializeField]
		private GameObject _connectedBackground;

		[SerializeField]
		private GameObject _disconnectedGroup;

		[SerializeField]
		private GameObject _processingGroup;

		[SerializeField]
		private TMP_Text _processingText;

		[SerializeField]
		private GameObject _connectedGroup;

		public ConnectSocialProviderWidget SocialProviderWidget => null;

		private void Awake()
		{
		}

		public void ToggleConnection()
		{
		}

		private void OnDisconnectResponse(UIDialogWindowResult response)
		{
		}

		public void RefreshVisuals()
		{
		}

		private void ShowInProgress()
		{
		}

		private void HandleOnConnected(AuthProvider provider)
		{
		}

		private void HandleOnFailed(AuthProvider provider)
		{
		}

		private void UpdateProcessingText(string text)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
