using System;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI.Schemas;

namespace SYBO.Subway.Meta
{
	public abstract class MilestoneProvider
	{
		private const string DefaultChallengeReviveKey = "generic_challenge_description";

		protected LocalizationManager _localizationManager;

		protected Milestone _data;

		[CompilerGenerated]
		private Action<Milestone> m_OnMilestoneReached;

		[CompilerGenerated]
		private Action m_OnMilestoneUpdated;

		private string _challengeID;

		private ReviveHintData _reviveHintData;

		private ChallengeInstanceData _challengeInstance;

		public Milestone Data => null;

		public event Action<Milestone> OnMilestoneReached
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

		public event Action OnMilestoneUpdated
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

		public MilestoneProvider(Milestone data)
		{
		}

		public abstract long GetCurrent();

		public long GetDifference()
		{
			return 0L;
		}

		public bool IsReached()
		{
			return false;
		}

		public virtual string GetLocalizedTitle()
		{
			return null;
		}

		public string GetImageID()
		{
			return null;
		}

		public MetaPlayer GetPlayer()
		{
			return null;
		}

		public UIColorSchema GetSchema()
		{
			return null;
		}

		public abstract void StartListening();

		public abstract void StopListening();

		protected void Check()
		{
		}

		public string GetLocalizedReviveHintHeadline()
		{
			return null;
		}

		public string GetLocalizedReviveHintDescription()
		{
			return null;
		}

		public string GetLocalizedMilestoneReachedHeadline()
		{
			return null;
		}

		public string GetLocalizedMilestoneReachedDescription()
		{
			return null;
		}

		public string GetAnalyticsReviveType()
		{
			return null;
		}
	}
}
