using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInAdsRemoved : UISlideIn
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subtext;

		[SerializeField]
		private HorizontalLayout _layout;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
