using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInFacebook : UISlideIn
	{
		public enum FacebookSlideInState
		{
			ConnectFailed = 0,
			ConnectSucceeded = 1,
			LoggedOut = 2
		}

		[SerializeField]
		private UILabel _statusLabel;

		[SerializeField]
		private UISprite _onlineIcon;

		[SerializeField]
		private UISprite _offlineIcon;

		[SerializeField]
		private Layout _layout;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
