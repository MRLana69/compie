using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class FTUEHoverboardSlice : FTUEPopupBase
	{
		private const int FreeHoverboardCount = 3;

		private const string FtueHoverboardsEntry = "ftueHoverboards";

		private const string ButtonTextId = "buttonText";

		[SerializeField]
		private TextMeshProUGUI _buttonText;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		public override void PrepareShow()
		{
		}

		public override void ButtonAction()
		{
		}

		public void Close()
		{
		}
	}
}
