using SYBO.Components.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class TopRunMedalWidget : MonoBehaviour
	{
		[SerializeField]
		private Image _medalImage;

		[SerializeField]
		private SYBOButton _button;

		public void SetMedalSprite(Sprite medalSprite)
		{
		}

		public void SetMedalClickedListener(UnityAction listener)
		{
		}
	}
}
