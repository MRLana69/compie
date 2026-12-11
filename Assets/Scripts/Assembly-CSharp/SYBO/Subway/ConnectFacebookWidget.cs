using SYBO.Auth.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class ConnectFacebookWidget : MonoBehaviour
	{
		[SerializeField]
		private ConnectSocialProviderWidget _socialProviderWidget;

		[SerializeField]
		private GameObject _connectToFacebookPrompt;

		[SerializeField]
		private GameObject _thinkingGroup;

		[SerializeField]
		private bool _hideWhenConnected;

		private void Awake()
		{
		}

		private void HandleOnConnectionStatusChanged(AuthProvider provider)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
