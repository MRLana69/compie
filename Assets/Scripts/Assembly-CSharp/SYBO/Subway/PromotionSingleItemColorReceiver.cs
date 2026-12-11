using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PromotionSingleItemColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private RewardContainerColorReceiver _rewardContainerColorReceiver;

		[SerializeField]
		private TextMeshProUGUI _priceText;

		[SerializeField]
		private TextMeshProUGUI _ownedText;

		[SerializeField]
		private Image _priceRibbon;

		[SerializeField]
		private Image _ownedRibbon;

		[SerializeField]
		private StripedBackgroundColorReceiver _bgColorReceiver;

		[SerializeField]
		private StripedBackgroundColorReceiver _ownedBgColorReceiver;

		private PromotionSingleItemWidgetColorSchema _schema;

		public void SetRewardContainerColorReceiver(RewardContainerColorReceiver colorReceiver)
		{
		}

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
