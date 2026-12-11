using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class TerrificTuesdayPanel : DailyEventPanel
	{
		[SerializeField]
		[Space]
		private TextMeshProUGUI _mysteryJackpotText;

		[SerializeField]
		private TextMeshProUGUI _superMysteryJackpotText;

		[SerializeField]
		private SYBOButton _buttonCheck;

		public override void SetData(string eventId)
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowMegaJackpotDisplay()
		{
		}
	}
}
