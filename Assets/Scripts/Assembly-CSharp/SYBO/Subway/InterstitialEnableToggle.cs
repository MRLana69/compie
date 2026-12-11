using SYBO.Components.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class InterstitialEnableToggle : SYBOButton
	{
		[SerializeField]
		private Image _toggleImage;

		[SerializeField]
		private Sprite _enableSprite;

		[SerializeField]
		private Sprite _disableSprite;
	}
}
