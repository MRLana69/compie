using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class UISeenModel : ModelBase
	{
		public const string FilePath = "ui_seen.json";

		[DataMember]
		public DateTime UpdateAppViewLastSeen;

		[DataMember]
		public List<string> FTUEPopupsSeen;

		[DataMember]
		public bool HasSeenFirstTimeWelcome;

		[DataMember]
		public string LastSeenDailyEvent;

		[DataMember]
		public string LastSeasonShownId;

		[DataMember]
		public string LastChallengePopupSeen;

		[DataMember]
		public Dictionary<string, bool> LocalMailsSeen;

		[DataMember]
		public Dictionary<string, DateTime> LastSeenTooltipIds;

		[DataMember]
		public Dictionary<PopupType, PopupSeenInfo> PopupSeenInfo;

		[DataMember]
		public DateTime LastSeenPopupTime;

		[DataMember]
		public Dictionary<string, PromotionSeenInfo> PromotionsSeenInfo;

		[DataMember]
		public Dictionary<string, DateTime> ChallengesSeenData;

		[DataMember]
		public Dictionary<string, PopupSeenInfo> CrossPromotionsPopupSeen;

		public override string Identifier => null;

		public override string FileName => null;

		public void UpdateAppUpdatedViewLastSeen()
		{
		}

		public void AddFTUEPopup(string id)
		{
		}

		public bool HasBeenSeen(string id)
		{
			return false;
		}

		public void AddSeenLocalMail(string id)
		{
		}

		public void MarkFirstTimeWelcome()
		{
		}

		public void SetLastSeenSeason(string seasonId)
		{
		}

		public void SetLastSeenDailyEvent(string value)
		{
		}

		public void MarkTooltipAsSeen(string tooltipId, DateTime nowTime)
		{
		}

		public void MarkChallengeFTUEAsSeen(string challengeId, DateTime startDate)
		{
		}

		public void MarkChallengePopupAsSeen(string challengeId)
		{
		}

		public bool HasSeenChallengeFTUE(string challengeId, DateTime startDate)
		{
			return false;
		}

		public PopupSeenInfo GetOrCreatePopupSeenInfo(PopupType type)
		{
			return null;
		}

		public void ClearOldPromotionSeenInfos(DateTime nowTime)
		{
		}

		public PromotionSeenInfo GetOrCreatePromotionSeenInfo(string key)
		{
			return null;
		}

		public PromotionSeenInfo CreateOrUpdatePromotionSeenInfo(string key, DateTime nowTime, int cooldownSeconds)
		{
			return null;
		}

		public PopupSeenInfo GetOrCreateCrossPromotionPopupSeenInfo(CrossPromotionPopupEntry crossPromotion)
		{
			return null;
		}

		public PopupSeenInfo GetOrCreateCrossPromotionPopupSeenInfo(string key)
		{
			return null;
		}

		public void MarkPopupAsSeen(PopupSeenInfo info, DateTime time, bool updateTime, bool updateCounts)
		{
		}
	}
}
