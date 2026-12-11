using System;
using UnityEngine;

namespace UI.Breadcrumbs
{
	public class Breadcrumb : MonoBehaviour
	{
		public enum BreadcrumbEvent
		{
			WordHunt = 0,
			WeeklyHunt = 1,
			MissionSet = 2,
			CloudSaveError = 3,
			CloudSaveConflict = 4,
			CloudSaveOk = 5
		}

		[Serializable]
		public class BreadcrumbSave
		{
			public string lastDailyWord;

			public long weeklyHuntPeriodExpireDateTicks;

			public int lastMissionSet;
		}

		[SerializeField]
		private bool _newMissionSet;

		[SerializeField]
		private bool _newWeeklyHunt;

		[SerializeField]
		private bool _newWordHunt;

		[SerializeField]
		private bool _cloudSaveError;

		[SerializeField]
		private bool _cloudSaveConflict;

		[SerializeField]
		private bool _cloudSaveOk;

		[SerializeField]
		private UISprite _normalBackground;

		[SerializeField]
		private UISprite _exclamationMark;

		[SerializeField]
		private UILabel _number;

		private void Start()
		{
		}

		public void EnableListeners(BreadcrumbEvent[] events)
		{
		}

		private void SetupNormalBreadcrumb(int breadcrumbNumber)
		{
		}

		private void SetupSpecialBreadcrumb(string spriteName)
		{
		}

		private void CheckIfListening()
		{
		}

		private void Update()
		{
		}

		private void CheckListeners()
		{
		}

		private bool CheckCloudSaveActive()
		{
			return false;
		}

		private bool CheckCloudSaveConflict()
		{
			return false;
		}

		private bool CheckCloudSaveError()
		{
			return false;
		}

		private bool CheckNewMissionSet()
		{
			return false;
		}

		private static bool CheckNewWeeklyHunt()
		{
			return false;
		}

		private static bool CheckNewWordhunt()
		{
			return false;
		}

		private void FakeSetupConflictBreadcrumb()
		{
		}

		public static void Consume(BreadcrumbEvent e)
		{
		}
	}
}
