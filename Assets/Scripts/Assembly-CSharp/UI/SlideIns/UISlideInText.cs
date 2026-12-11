using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInText : UISlideIn
	{
		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UILabel _line1;

		[SerializeField]
		private HorizontalLayout _horizontalLayout;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}

		private void CalculateBoxHeight()
		{
		}
	}
}
