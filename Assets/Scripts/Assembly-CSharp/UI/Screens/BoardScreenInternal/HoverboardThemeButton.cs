using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Screens.BoardScreenInternal
{
	public class HoverboardThemeButton : MonoBehaviour
	{
		public delegate void OnPressEvent(int index);

		public enum ThemeState
		{
			NotOwned = 0,
			OwnedAndInactive = 1,
			OwnedAndActive = 2,
			NotPurchaseable = 3,
			BundleState = 4
		}

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private GameObject giftBuble;

		[SerializeField]
		private GameObject newBuble;

		[SerializeField]
		private GameObject selectedCircle;

		[SerializeField]
		private GameObject ownedCircle;

		[SerializeField]
		private GameObject _lockIcon;

		private HoverboardThemes.ThemeIdentifier _identifier;

		[CompilerGenerated]
		private OnPressEvent m_OnPress;

		public int themeIndex { get; private set; }

		public event OnPressEvent OnPress
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void InitButton(string iconName, Color32 bgColor, Color32 iconColor, int index)
		{
		}

		public void SetActiveBubbles(bool enableGiftBuble, bool enableNewBuble)
		{
		}

		public void SetCurrentState(ThemeState newState)
		{
		}

		[UsedImplicitly]
		public void ButtonPressed()
		{
		}
	}
}
