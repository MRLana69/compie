using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInTopRunTimer : UISlideIn
	{
		[SerializeField]
		private UILabel _topRunLabel;

		[SerializeField]
		private UILabel _timerLabel;

		[SerializeField]
		private Layout _layout;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
