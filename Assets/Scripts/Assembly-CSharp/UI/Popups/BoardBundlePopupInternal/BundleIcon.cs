using System;
using Info;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups.BoardBundlePopupInternal
{
	[Serializable]
	internal class BundleIcon
	{
		[SerializeField]
		private UISprite _bundleIconFrame;

		[SerializeField]
		private UISprite _bundleIconBackground;

		[SerializeField]
		private UISprite _bundleIcon;

		[SerializeField]
		private UILabel _bundleIconLabel;

		[SerializeField]
		private HorizontalLayout _layout;

		public void SetupTheme(Boards.BoardId boardId, int theme)
		{
		}

		public void SetupTheme(HoverboardThemes.HoverboardTheme themeInfo)
		{
		}

		public void SetupDefaultTheme(Boards.BoardId boardId)
		{
		}

		public void EnableOrDisableTheme(bool enable)
		{
		}
	}
}
