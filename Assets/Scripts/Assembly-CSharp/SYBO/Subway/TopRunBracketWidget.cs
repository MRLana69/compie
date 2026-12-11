using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class TopRunBracketWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _bracketNameLabel;

		[SerializeField]
		private TopRunScoreWidget _playerScorePrefab;

		[SerializeField]
		private RectTransform _playerScoreRoot;

		[SerializeField]
		private TopRunBracketInfoButtonController _infoButtonController;

		private string _bracketNameKey;

		public TopRunScoreWidget PlayerScorePrefab => null;

		public RectTransform PlayerScoreRoot => null;

		public void SetData(string bracketId, TopRunGroup activeTopRun, RectTransform tooltipContainer)
		{
		}

		private string GetLocalizedName()
		{
			return null;
		}
	}
}
