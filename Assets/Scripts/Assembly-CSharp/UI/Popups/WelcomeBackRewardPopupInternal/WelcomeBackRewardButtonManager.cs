using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups.WelcomeBackRewardPopupInternal
{
	public class WelcomeBackRewardButtonManager : MonoBehaviour
	{
		private Color _normalColor;

		private Color _pressedColor;

		[SerializeField]
		private UISprite _buttonFill;

		[SerializeField]
		private UISprite _buttonHighlightFill;

		[CompilerGenerated]
		private Action m_OnClicked;

		public event Action OnClicked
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

		public void SetButtonColors(Color normalColor, Color pressedColor)
		{
		}

		[UsedImplicitly]
		private void OnPress(bool pressed)
		{
		}

		private Color GetButtonColor(bool pressed)
		{
			return default;
		}

		private void ChangeColor(Color newColor)
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}
	}
}
