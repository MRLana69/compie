using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyVideoPopup : Slice
	{
		[SerializeField]
		private DailyVideoWidget _widgetPrefab;

		[SerializeField]
		private RectTransform _contentRoot;

		[SerializeField]
		private UITimeUpdater _timer;

		private List<DailyVideoWidget> _widgets;

		private RewardItemData[] _videoRewards;

		private bool _requestRefresh;

		public override void PrepareShow()
		{
		}

		private void SetupContent()
		{
		}

		private void OnTimeExpired()
		{
		}

		private void OnVideoWatched(int index)
		{
		}
	}
}
