using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Services;

namespace SYBO.Subway.Meta
{
	public class DataProtectionManager
	{
		private const int SafeAgeOfConsentThreshold = 16;

		private const int JobNotFoundErrorKind = 5;

		private static readonly AgeGroupsData DefaultAgeGroups;

		private AgeDefinedDataEvent _ageSetAnalyticsEvent;

		private DataProcessingJob _lastJobFound;

		private AgeGroupsData AgeGroups => null;

		public virtual bool ShouldAskForDataConsent()
		{
			return false;
		}

		public virtual bool HasAgeData()
		{
			return false;
		}

		public virtual bool IsOfLegalAgeForConsent()
		{
			return false;
		}

		public virtual bool AreSocialProvidersAllowed()
		{
			return false;
		}

		private int GetLocalMinimumConsentAge()
		{
			return 0;
		}

		public bool IsOfSafeAge()
		{
			return false;
		}

		public void SetUserAge(int age)
		{
		}

		public void SetConsent(ConsentStatus consentStatus)
		{
		}

		public Task<DataProcessingJob> RequestDownload()
		{
			return null;
		}

		public void CleanJobStatus()
		{
		}

		public void RequestFinishDeletionAction()
		{
		}

		private void OnFinishDeletionAction(UIDialogWindowResult result)
		{
		}

		public Task<DataProcessingJob> RequestDeletion()
		{
			return null;
		}

		private Task FinishDeletion()
		{
			return null;
		}

		public bool HasAnyDeletionJobPending()
		{
			return false;
		}

		public Task<DataProcessingJob> GetStatus()
		{
			return null;
		}
	}
}
