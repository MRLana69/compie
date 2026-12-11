using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UI.Generic;
using UI.Generic.Layout;
using UI.Pages.MissionsPageInternal;
using UI.Screens.PauseScreenInternal;
using UnityEngine;

namespace UI.Screens
{
	public class PauseScreen : UIScreen
	{
		[SerializeField]
		private UIWidget _guideWidget;

		[SerializeField]
		private GameObject _dailyChallenge;

		[SerializeField]
		private UILabel _dailyChallengeMainTitle;

		[SerializeField]
		private UILabel _dailyChallengeSubTitle;

		[SerializeField]
		private UIWidget _slotForDailyChallengeItemLoad;

		[SerializeField]
		private DailyChallengeRewardHelper _dailyChallengeRewardHelper;

		[SerializeField]
		private TimerHelper _timerPrefab;

		private TimerHelper _timer;

		[SerializeField]
		private GameObject _topRun;

		[SerializeField]
		private UILabel _topRunMainTitle;

		[SerializeField]
		private UILabel _topRunSubTitle;

		[SerializeField]
		private UILabel _topRunWeekLabel;

		[SerializeField]
		private UILabel _topRunDaysLeftLabel;

		[SerializeField]
		private UISprite _countryFlag;

		[SerializeField]
		private Layout _topRunLayot;

		private bool _topRunReady;

		[SerializeField]
		private GameObject _topRunMedalGuideSprite;

		[SerializeField]
		private GameObject _diamondMedalPrefab;

		[SerializeField]
		private GameObject _goldMedalPrefab;

		[SerializeField]
		private GameObject _silverMedalPrefab;

		[SerializeField]
		private GameObject _bronzeMedalPrefab;

		private readonly GameObject[] _topRunMedals;

		private const float MODEL_SCALE = 0.75f;

		private static readonly Vector3 DIAMOND_POSITION;

		private static readonly Vector3 DIAMOND_ROTATION;

		private static readonly Vector3 DIAMOND_SCALE;

		private static readonly Vector3 GOLD_POSITION;

		private static readonly Vector3 GOLD_ROTATION;

		private static readonly Vector3 GOLD_SCALE;

		private static readonly Vector3 SILVER_POSITION;

		private static readonly Vector3 SILVER_ROTATION;

		private static readonly Vector3 SILVER_SCALE;

		private static readonly Vector3 BRONZE_POSITION;

		private static readonly Vector3 BRONZE_ROTATION;

		private static readonly Vector3 BRONZE_SCALE;

		[SerializeField]
		private UILabel _missionsMainTitle;

		[SerializeField]
		private UILabel _missionSubTitle;

		[SerializeField]
		private UIWidget _slotForMissionItemLoad;

		[SerializeField]
		private GameObject _missionCellPrefab;

		[SerializeField]
		private MissionSetProgress _missionSetProgressPrefab;

		private MissionSetProgress _missionSetProgress;

		[SerializeField]
		private Layout[] _missionCellLayouts;

		private int _missionCellHeight;

		private float _cellAnimationDuration;

		private float _cellAnimationDelay;

		private int _currentSet;

		private const int MAX_MULTIPLIER = 30;

		[SerializeField]
		private UIWidget _footerGuide;

		[SerializeField]
		private ResumeButtonHelper _resumeButtonHelper;

		[SerializeField]
		private UILabel _homeButtonLabel;

		[SerializeField]
		private UILabel _settingsButtonLabel;

		[SerializeField]
		private UILabel _resumeButtonLabel;

		public static bool pauseScreenIsShown;

		private const int NUMBER_OF_MISSIONS_IN_SET = 3;

		private MissionInfo[][] _missionInfos;

		private List<MissionCell>[] _missionCells;

		private int GetCurrentSetIndex()
		{
			return 0;
		}

		private int GetOtherSetIndex()
		{
			return 0;
		}

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void BackButtonPressed()
		{
		}

		private void SelectTopSection()
		{
		}

		private void RefreshDailyChallenge()
		{
		}

		private void RefreshTopRun()
		{
		}

		private static string FormatTopRunTimeLeft(TimeSpan ts)
		{
			return null;
		}

		private void Add3DModels()
		{
		}

		private void Add3DModel(int index, GameObject prefab, Vector3 position, Vector3 rotation, Vector3 scale)
		{
		}

		private void MedalIconPositioning(GameObject medalGameObject, Vector3 positionOffset, Vector3 rotation, Vector3 scale)
		{
		}

		private void Destroy3DMedals()
		{
		}

		private void ResetTransform(Transform trans, Vector3 newPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
		}

		private void RefreshMissionInfos()
		{
		}

		private void CreateNewMissionCells()
		{
		}

		private int CalculateCellHeight(UIWidget guideWidget)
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

		private void RefreshMissionSubtitle()
		{
		}

		private void OnMissionCellAnimationComplete(int completedMissionsCount)
		{
		}

		private IEnumerator MissionCompleteAnimation(int completedMissionsCount)
		{
			return null;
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

		private void OnApplicationPause(bool paused)
		{
		}

		public bool IsWaiting()
		{
			return false;
		}

		[UsedImplicitly]
		public void HomeButtonClicked()
		{
		}
	}
}
