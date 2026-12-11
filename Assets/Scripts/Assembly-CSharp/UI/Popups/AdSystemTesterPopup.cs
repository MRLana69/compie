using System.Collections.Generic;
using Kiloo.Common.Ads;
using UnityEngine;

namespace UI.Popups
{
	public class AdSystemTesterPopup : UIPopup
	{
		[SerializeField]
		private GameObject _adCacheSlotCellPrefab;

		[SerializeField]
		private GameObject _cellParent;

		[SerializeField]
		private GameObject _adProviderCellPrefab;

		[SerializeField]
		private UITable _cellParentTable;

		private ICollection<AdCacheSlotInfo> _adSlots;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}
	}
}
