using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInCharacterEventHelper : UISlideIn
	{
		[SerializeField]
		private UILabel _textLabel;

		[SerializeField]
		private UILabel _shadowLabel;

		[SerializeField]
		private Layout _layout;

		private string _myColorActive;

		private string _myColorInactive;

		private string _shadowColorActive;

		private string _shadowColorInactive;

		private void Awake()
		{
		}

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}

		private void StoreColors()
		{
		}

		private void UpdateCharacterEventWord(int letterMask, string extraInfo)
		{
		}

		private bool IsFilteredCharacter(char newChar)
		{
			return false;
		}
	}
}
