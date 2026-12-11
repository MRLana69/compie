using UI.RenderTexture;
using UnityEngine;

namespace UI.SlideIns
{
	public class UiSlideInFirstPurchaseBonus : UISlideIn
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subTitle;

		[SerializeField]
		private FirstPurchaseBonusRenderTextureSetup _firstPurchaseBonusRenderTextureSetup;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
