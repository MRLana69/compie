using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class PromotionsButtonWidget : MonoBehaviour
	{
		[SerializeField]
		private PromotionMenuButton[] _promotionButtons;

		[SerializeField]
		private GameObject _freeTokenBoxButton;

		[SerializeField]
		private CrossPromotionButton _crossPromotionButton;

		public void ShowPromotions()
		{
		}

		private void ShowGenericPromotions()
		{
		}

		private void ShowPromotion(HomeButtonPromotionDisplayData promotionDisplay, ScheduledPromotionData data, PromotionMenuButton button)
		{
		}

		private void ShowFreeTokenButton()
		{
		}

		private void ShowXPromoButton()
		{
		}
	}
}
