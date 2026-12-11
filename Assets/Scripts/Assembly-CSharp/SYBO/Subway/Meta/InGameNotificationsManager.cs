using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SYBO.Subway.Meta
{
	public class InGameNotificationsManager
	{
		[CompilerGenerated]
		private Action m_OnChange;

		private bool _stopBroadcasting;

		public event Action OnChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Initialize()
		{
		}

		private void OnTopRunModelChanged(ModelBase model)
		{
		}

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void HandleOnGameDataProcessed()
		{
		}

		public void GatherNotifications()
		{
		}

		private void TryToBroadcastChange()
		{
		}

		private void AddOrUpdateMissionsNotification()
		{
		}

		private void AddPromotionNotifications()
		{
		}

		private void HandleOnMailUpdated()
		{
		}

		private void AddMailNotification(int index)
		{
		}

		private void AddCharacterNotifications()
		{
		}

		private void AddBoardNotifications()
		{
		}

		private void AddMeMainNotifications()
		{
		}

		private void AddFreeLootboxNotifications()
		{
		}

		public void RefreshTopRunNotification()
		{
		}

		private void AddAchievementNotifications()
		{
		}

		private void AddSeasonHuntNotifications()
		{
		}

		private void AddChallengesNotifications()
		{
		}

		private void AddOrUpdateCalendarNotifications()
		{
		}

		private bool OnlyAchievementsRelated(InGameNotificationInstance obj)
		{
			return false;
		}

		private bool OnlySeasonHuntRelated(InGameNotificationInstance obj)
		{
			return false;
		}

		private bool OnlyStoreRelated(InGameNotificationInstance obj)
		{
			return false;
		}

		private bool OnlyMailRelated(InGameNotificationInstance obj)
		{
			return false;
		}

		private bool OnlyChallengeRelated(InGameNotificationInstance obj)
		{
			return false;
		}

		protected virtual void RefreshNotifications(AvailableCharacter character)
		{
		}

		protected virtual void RefreshNotifications(AvailableBoard board)
		{
		}

		public void AddOrUpdateNotification(string id, UINotificationType type, DateTime expirationDate = default(DateTime), bool canBeSeen = true)
		{
		}

		public void RemoveNotification(string id, UINotificationType type)
		{
		}

		public void ClearNotification(InGameNotificationInstance instance, bool doNotify = true)
		{
		}

		public void ClearNotifications(string nodePath)
		{
		}

		public void ClearNotifications(List<InGameNotificationInstance> notifications)
		{
		}

		public void RefreshPermanentNotification(string id, UINotificationType type, bool isVisible, bool canBeSeen = true)
		{
		}

		protected InGameNotificationInstance GetNotification(string id, UINotificationType type)
		{
			return null;
		}

		public List<InGameNotificationInstance> GetNotifications(string filter, bool includeSeen = false)
		{
			return null;
		}

		private bool FilterMatchesPath(string filter, string path)
		{
			return false;
		}

		public bool IsNotificationActive(string nodePath, bool includeSeen = false)
		{
			return false;
		}

		public bool AreStoreNotifications()
		{
			return false;
		}

		public bool AreOfferNotifications()
		{
			return false;
		}

		public bool AreMissionsNotifications()
		{
			return false;
		}

		public bool AreAchievementsNotifications()
		{
			return false;
		}
	}
}
