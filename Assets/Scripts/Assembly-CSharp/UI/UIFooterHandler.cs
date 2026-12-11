using UnityEngine;

namespace UI
{
	public class UIFooterHandler : MonoBehaviour
	{
		[SerializeField]
		public UIButtonOverlayOff button0;

		[SerializeField]
		public UIButtonOverlayOff button1;

		[SerializeField]
		public UIButtonOverlayOff button2;

		[SerializeField]
		public UIButtonOverlayOff button3;

		public GameObject coinshopDiscount;

		public GameObject specialSaleCoinshopDiscount;

		public GameObject shopDailyGift;

		[SerializeField]
		private UISprite[] discountStickers;

		[SerializeField]
		private UILabel[] discountStickerLabels;

		[SerializeField]
		private UISprite specialSaleDiscountSticker;

		[SerializeField]
		private UILabel specialSaleDiscountStickerLabel;

		public void HandleStickers()
		{
		}
	}
}
