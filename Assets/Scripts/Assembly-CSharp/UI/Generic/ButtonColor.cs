using JetBrains.Annotations;
using UnityEngine;

namespace UI.Generic
{
	public class ButtonColor : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _widget;

		[SerializeField]
		private Color _normalColor;

		[SerializeField]
		private Color _pressedColor;

		public Color SetNormalColor
		{
			set
			{
			}
		}

		public Color SetPressedColor
		{
			set
			{
			}
		}

		public void Setup(UIWidget widget, Color normal, Color pressed)
		{
		}

		[UsedImplicitly]
		private void OnPress(bool pressed)
		{
		}

		private void TakeNormalColorFromWidget()
		{
		}

		private void MakePressedFromNormalColor()
		{
		}

		public void TransferFromUIButtonColor(UIWidget w, Color normalColor, Color pressedColor)
		{
		}
	}
}
