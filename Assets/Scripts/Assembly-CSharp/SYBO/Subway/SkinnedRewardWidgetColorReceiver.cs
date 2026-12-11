using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SkinnedRewardWidgetColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private StripedBackgroundColorReceiver _defaultBackgroundReceiver;

		[SerializeField]
		private BackgroundLabelColorReceiver _labelDisplayReceiver;

		[SerializeField]
		private TextMeshProUGUI _bodyText;

		[SerializeField]
		private Image _overlay;

		private SkinRewardColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}

		public override void ApplyStateColorData(StateColorData[] data, SkinState currentState)
		{
		}
	}
}
