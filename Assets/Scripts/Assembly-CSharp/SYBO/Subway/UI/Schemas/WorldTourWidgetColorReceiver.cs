using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway.UI.Schemas
{
	public class WorldTourWidgetColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _scoreTypeBg;

		[SerializeField]
		private Image _rewardsInfoBg;

		[SerializeField]
		private Image _lockedOverlay;

		[SerializeField]
		private Image _lockedInfoBg;

		[SerializeField]
		private StripedBackgroundColorReceiver _widgetBgColorReceiver;

		[SerializeField]
		private TimerColorReceiver _timerColorReceiver;

		[SerializeField]
		private TextMeshProUGUI _headline;

		[SerializeField]
		private TextMeshProUGUI _secondaryHeadline;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
