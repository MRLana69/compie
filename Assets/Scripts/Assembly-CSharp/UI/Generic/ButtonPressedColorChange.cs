using JetBrains.Annotations;
using UnityEngine;

namespace UI.Generic
{
	public class ButtonPressedColorChange : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _widget;

		public Color normalColor { private get; set; }

		public Color pressedColor { private get; set; }

		[UsedImplicitly]
		private void OnPress(bool pressed)
		{
		}
	}
}
