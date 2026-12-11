using System;
using JetBrains.Annotations;
using UnityEngine;
using WeeklyHunt;

namespace UI.Pages.WeeklyHuntPageInternal
{
	public class WeekCell : MonoBehaviour
	{
		public class WeekCellPayload
		{
			public Action<WeeklyHuntData.PrizePeriodId> clicked;

			public WeeklyHuntData.PrizePeriodId periodId;

			public string label;
		}

		[SerializeField]
		private UISprite _cellBG;

		[SerializeField]
		private UISprite _dottedLine;

		[SerializeField]
		private UILabel _weekLabel;

		[SerializeField]
		private UILabel _statusLabel;

		[SerializeField]
		private Collider _collider;

		private int _inactiveBottomAnchorOffset;

		private int _activeBottomAnchorOffset;

		private Action<WeeklyHuntData.PrizePeriodId> _clickedAction;

		private WeeklyHuntData.PrizePeriodId _periodId;

		public WeeklyHuntData.PrizePeriodId periodId => WeeklyHuntData.PrizePeriodId.None;

		public void Init(WeekCellPayload payload)
		{
		}

		public void SetCellActive(bool active)
		{
		}

		public void UpdateStatus()
		{
		}

		[UsedImplicitly]
		public void OnClicked()
		{
		}
	}
}
