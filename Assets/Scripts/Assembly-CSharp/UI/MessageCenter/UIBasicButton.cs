using JetBrains.Annotations;
using UnityEngine;

namespace UI.MessageCenter
{
	public class UIBasicButton : MonoBehaviour
	{
		public enum Trigger
		{
			OnClick = 0,
			OnMouseOver = 1,
			OnMouseOut = 2,
			OnPress = 3,
			OnRelease = 4
		}

		public Trigger trigger;

		[UsedImplicitly]
		protected void OnHover(bool isOver)
		{
		}

		[UsedImplicitly]
		protected void OnPress(bool isPressed)
		{
		}

		[UsedImplicitly]
		protected void OnClick()
		{
		}

		protected virtual void Send()
		{
		}
	}
}
