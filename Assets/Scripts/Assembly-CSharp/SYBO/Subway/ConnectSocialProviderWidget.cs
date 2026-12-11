using System.Threading.Tasks;
using UnityEngine;

namespace SYBO.Subway
{
	public class ConnectSocialProviderWidget : MonoBehaviour
	{
		public SocialProviderID SocialProviderID;

		private SocialConnectionStatus _connectionStatus;

		public SocialConnectionStatus ConnectionStatus
		{
			get
			{
				return SocialConnectionStatus.NotAvailable;
			}
			private set
			{
			}
		}

		public void RefreshState()
		{
		}

		public void ConnectOrDisconnect()
		{
		}

		private void GiveProviderRewards()
		{
		}

		private Task<bool> ConnectToProvider()
		{
			return null;
		}

		private Task DisconnectFromProvider()
		{
			return null;
		}
	}
}
