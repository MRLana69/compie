using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class VisualLootEntryWidget : MonoBehaviour
	{
		private const string LootboxTokenGenericTitleKey = "ui.openLootbox.tokens";

		private const string LootboxTrophyGenericTitleKey = "ui.openLootbox.trophies";

		private const string LootboxSeasonTokenGenericTitleKey = "ui.seasonHunt.seasonTokens";

		[SerializeField]
		private TMP_Text _nameText;

		[SerializeField]
		private TMP_Text _amountText;

		[SerializeField]
		private TMP_Text _chanceText;

		[SerializeField]
		private Image _entryImage;

		private UIItemVisualsSystem _uIItemVisualsSystem;

		public void Populate(LootTableVisualEntry entry)
		{
		}

		private void SetImage(LootTableVisualEntry entry)
		{
		}
	}
}
