using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class CrossPromotionButton : MonoBehaviour
	{
		[SerializeField]
		private ImageLoader _widgetIconLoader;

		[SerializeField]
		private Image _backgroundImage;

		private CrossPromotionPopupEntry _buttonCrossPromotion;

		private CrossPromotionPopupEntry _relatedCrossPromotion;

		public void Initialize(CrossPromotionPopupEntry buttonCrossPromotion, CrossPromotionPopupEntry relatedCrossPromotion)
		{
		}

		public void HandleButtonPressed()
		{
		}
	}
}
