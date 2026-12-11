using SYBO.Common;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ScoreWidget<T> : UIRecycleScrollingElement where T : MetaPlayer
	{
		[SerializeField]
		private Color _meColor;

		[SerializeField]
		private Color _meTextColor;

		[SerializeField]
		private Color[] _alternatingColors;

		[SerializeField]
		private Color _defaultTextColor;

		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private ProfileImageLoaderWidget _profileImage;

		[SerializeField]
		private TMP_Text _playerNameText;

		[SerializeField]
		protected NumberLocalized _playerScoreText;

		public T MetaPlayer { get; private set; }

		public virtual void BuildWidget(T metaPlayer, int position)
		{
		}

		public void RefreshImage()
		{
		}

		public void CleanupPlayerData()
		{
		}

		private void OnDestroy()
		{
		}

		protected virtual void SetBackgroundColor(Color backgroundColor)
		{
		}

		protected virtual void SetTextColor(Color textColor)
		{
		}
	}
}
