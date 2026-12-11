using SYBO.Components.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class LootBoxContentPopupSlice : Slice
	{
		[SerializeField]
		private Transform _content;

		[SerializeField]
		private VisualLootEntryWidget _lootTableEntryWidgetPrefab;

		[SerializeField]
		private TextMeshProUGUI _lootBoxTypeText;

		private UIItemVisualsSystem _uIItemVisualsSystem;

		[SerializeField]
		private Image _boxImage;

		public override void PrepareShow()
		{
		}
	}
}
