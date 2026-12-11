using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class WorldTourSlice : Slice
	{
		private const int SecondsToStoreScroll = 60;

		[SerializeField]
		private WorldTourEventWidget _widgetPrefab;

		[SerializeField]
		private WorldTourHeaderWidget _headerPrefab;

		[SerializeField]
		private WorldTourSectionWidget _sectionPrefab;

		[SerializeField]
		private GameObject _outOfSeasonPrefab;

		[SerializeField]
		private RectTransform _scrollContent;

		[SerializeField]
		private ScrollListSnapping _scrollList;

		private List<WorldTourCategoryWidget> _categoryWidgets;

		private List<WorldTourEventWidget> _eventWidgets;

		private GameObject _outOfSeasonInstance;

		public override void PrepareShow()
		{
		}

		private void HandleBackNavigation()
		{
		}

		private void OnClearChallenge(ChallengeInstanceData instanceData)
		{
		}

		private void OnProfileMerged(ProfileModel m)
		{
		}

		private void Refresh()
		{
		}

		private void ClearContent()
		{
		}

		public override void PrepareHide()
		{
		}

		private List<ChallengeInstanceData> GetVisibleChallenges(string[] challengeIds)
		{
			return null;
		}

		private WorldTourCategoryWidget GetHeaderPrefab(ChallengeUiCategoryType type)
		{
			return null;
		}

		public static WorldTourStateInfo BuildStateInfoToChallenge(string challengeId)
		{
			return null;
		}
	}
}
