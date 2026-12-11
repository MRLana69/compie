using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class TimerColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private Image _bg;

		[SerializeField]
		private Image[] _animatedImages;

		[SerializeField]
		private TextMeshProUGUI _timerText;

		[SerializeField]
		private TextMeshProUGUI _endsInText;

		private TimerColorData _data;

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
