using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class DiscountBadgeColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image[] _bg;

		[SerializeField]
		private TextMeshProUGUI[] _discountTexts;

		private DiscountBadgeColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
