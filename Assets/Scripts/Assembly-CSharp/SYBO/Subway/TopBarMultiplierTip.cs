using System;
using SYBO.Subway.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class TopBarMultiplierTip : SimpleTooltip<TooltipData>
	{
		private const string HeaderTextId = "ui.crewBonus.tooltip_level";

		[SerializeField]
		private Color _missionTargetColor;

		[SerializeField]
		private TextMeshProUGUI _missionMultiplierText;

		[SerializeField]
		private MultiplierTooltipEntry _permanentMultiplierEntry;

		[SerializeField]
		private MultiplierTooltipEntry _crewMultiplierEntry;

		[SerializeField]
		private MultiplierTooltipEntry _characterMultiplierEntry;

		[SerializeField]
		private MultiplierTooltipEntry _boardMultiplierEntry;

		protected override void OnInitialize(TooltipData data)
		{
		}

		public void ShowAt(RectTransform referenceTransform)
		{
		}

		public void Show()
		{
		}

		private void SetMissionMultiplierText()
		{
		}

		private void UpdatePermanentMultiplier()
		{
		}

		private void UpdateCrewMultiplier(TimeSpan timeLeft)
		{
		}

		private void UpdateCharacterMultiplier(TimeSpan timeLeft)
		{
		}

		private void UpdateBoardMultiplier(TimeSpan timeLeft)
		{
		}

		public void Hide()
		{
		}
	}
}
