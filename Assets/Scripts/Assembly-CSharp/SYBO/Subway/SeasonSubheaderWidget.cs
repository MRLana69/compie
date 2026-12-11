using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonSubheaderWidget : ShopWidget
	{
		[SerializeField]
		private GameObject _subBannerRoot;

		[SerializeField]
		private TMP_Text _ownedMultiplier;

		[SerializeField]
		private TMP_Text _totalMultiplier;

		private List<CrewBonusEntryData> _bonusEntriesForThis;

		public void OnEnable()
		{
		}

		public void OnDisable()
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		private void RefreshSubBanner()
		{
		}

		private bool IsProductOwned(string id)
		{
			return false;
		}
	}
}
