using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInGift : UISlideIn
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _gift;

		[SerializeField]
		private HorizontalLayout _layout;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
