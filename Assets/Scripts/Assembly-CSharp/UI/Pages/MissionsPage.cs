using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UI.Footer;
using UI.Generic.Layout;
using UI.Pages.MissionsPageInternal;
using UnityEngine;

namespace UI.Pages
{
	public class MissionsPage : Page
	{
		public const int PAGE_INDEX = 1;

		[SerializeField]
		private PageTop _topPrefab;

		private PageTop _top;

		[SerializeField]
		private GameObject _missionCellPrefab;

		[SerializeField]
		private Layout[] _missionCellLayouts;

		[SerializeField]
		private float _cellAnimationDuration;

		[SerializeField]
		private float _cellAnimationDelay;

		private int _currentSet;

		[SerializeField]
		private MissionSetProgress _missionSetProgressPrefab;

		private MissionSetProgress _missionSetProgress;

		private int _cellHeight;

		private MissionInfo[][] _missionInfos;

		private List<MissionCell>[] _missionCells;

		private const int MAX_MULTIPLIER = 30;

		private const int MISSION_COUNT_IN_SET = 3;

		private int _currentMissionSetCompletedSum;

		private bool _missionCompleteAnimationInProgress;

		private PageTop.EventsPageTopPayload _topPayload;

		private int GetCurrentSetIndex()
		{
			return 0;
		}

		private int GetOtherSetIndex()
		{
			return 0;
		}

		public override FooterButton.FooterPayload GetButtonPayload()
		{
			return null;
		}

		public override void Init(UIWidget pageGuideWidget)
		{
		}

		public override void Show()
		{
		}

		public override void Hide()
		{
		}

		private void DisplayCelebrationPopupIfNeeded()
		{
		}

		private IEnumerator DelayedQueueCelebrationPopup()
		{
			return null;
		}

		private void RefreshMissionInfos()
		{
		}

		private void CreateNewMissionCells()
		{
		}

		private void OnMissionCellAnimationComplete(int completedMissionsCount)
		{
		}

		private IEnumerator MissionCompleteAnimation(int completedMissionsCount)
		{
			return null;
		}

		private int CalculateCellHeight(UIWidget pageGuideWidget)
		{
			return 0;
		}

		private void RefreshCurrentCells()
		{
		}

		private void ResetCellPositions()
		{
		}

		private void DestroyOtherMissionCells()
		{
		}

		private void RefreshPageTitles(bool useEffect = false)
		{
		}

		[UsedImplicitly]
		private void AnimateNewMissionSet()
		{
		}

		private IEnumerator AnimateCell(Transform cellTransform, float startX, float endX, Action onComplete = null)
		{
			return null;
		}

		private float GetTotalMissionCellAnimationTime()
		{
			return 0f;
		}
	}
}
