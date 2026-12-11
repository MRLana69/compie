using System;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class TopRunScoreWidget : ScoreWidget<TournamentMetaPlayer>
	{
		[SerializeField]
		private TopRunMedalWidget _playerMedal;

		[SerializeField]
		private RectTransform _medalPopupAnchor;

		[SerializeField]
		private RectTransform _multiplierPopupAnchor;

		[SerializeField]
		private AddedMultiplierWidget _multiplierWidget;

		[SerializeField]
		private bool _refreshOnEnable;

		private Action<TournamentMetaPlayer, RectTransform> _medalClickedCallback;

		private Action<TournamentMetaPlayer, RectTransform> _multiplierClickedCallback;

		private void OnEnable()
		{
		}

		public override void BuildWidget(TournamentMetaPlayer metaPlayer, int position)
		{
		}

		public void RefreshWidget()
		{
		}

		public void SetRefreshOnEnable(bool refreshOnEnable)
		{
		}

		public void SetupMedal(Sprite medalSprite, Action<TournamentMetaPlayer, RectTransform> showMedalInfoCallback)
		{
		}

		public void Clear()
		{
		}

		public void SetupMultiplier(Action<TournamentMetaPlayer, RectTransform> showMultiplierInfoCallback)
		{
		}

		public void HandleOnMedalClicked()
		{
		}

		public void HandleOnMultiplierClicked()
		{
		}
	}
}
