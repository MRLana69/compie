using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ThumbnailsContainerColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _baseBg;

		private TextMeshProUGUI[] _texts;

		private ThumbnailColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}

		public void SetTextReceivers(TextMeshProUGUI[] textsReceivers)
		{
		}

		private void ApplyLatestColorData()
		{
		}
	}
}
