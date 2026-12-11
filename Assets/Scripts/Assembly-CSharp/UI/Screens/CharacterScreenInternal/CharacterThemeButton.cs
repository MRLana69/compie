using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Screens.CharacterScreenInternal
{
	public class CharacterThemeButton : MonoBehaviour
	{
		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private GameObject _giftBubble;

		[SerializeField]
		private GameObject _newBubble;

		[SerializeField]
		private GameObject _lockIcon;

		[SerializeField]
		private UISprite _limitedGiftBubble;

		[SerializeField]
		private UISprite _limitedGiftIcon;

		[CompilerGenerated]
		private Action<int> m_OnPress;

		public int themeIndex { get; private set; }

		public event Action<int> OnPress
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

		public void SetOutfitColors(Color32 bgColor, Color32 iconColor, int index)
		{
		}

		public void SetActiveBubbles(bool enableGiftBubble, bool enableNewBubble, bool enableLimitedGiftBubble)
		{
		}

		public void SetLockIconEnabled(bool state)
		{
		}

		[UsedImplicitly]
		public void ButtonPressed()
		{
		}
	}
}
