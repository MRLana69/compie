using JetBrains.Annotations;
using UnityEngine;

namespace UI.MessageCenter
{
	public class UIButtonChangeScreen : UIBasicButton
	{
		public enum ScreenChangeType
		{
			PushScreen = 0,
			SwitchScreen = 1,
			BackToPrevious = 2,
			QueuePopup = 3,
			ClosePopup = 4,
			PushPopup = 5
		}

		public ScreenChangeType screenChangeType;

		[SerializeField]
		private string _screenName;

		[SerializeField]
		private string _popupName;

		private string[] _popups;

		private string[] _screens;

		public string PopupName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[UsedImplicitly]
		private void UpdateAndSortLists()
		{
		}

		public string GetScreenOrPopupName()
		{
			return null;
		}

		[UsedImplicitly]
		private bool ShowScreens()
		{
			return false;
		}

		[UsedImplicitly]
		private bool ShowPopups()
		{
			return false;
		}

		protected override void Send()
		{
		}
	}
}
