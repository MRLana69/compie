using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using SYBO.Ads.Authorization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class DataConsentModel : ModelBase
	{
		public const string FilePath = "data_consent.json";

		[CompilerGenerated]
		private Action m_OnConsentStatusChanged;

		[DataMember]
		public int Age;

		[DataMember]
		public DateTime RegistrationDate;

		[DataMember]
		public ConsentStatus Consent;

		[DataMember]
		public ATTrackingManagerAuthorizationStatus ATTAuthorizationStatus;

		[DataMember]
		public string Region;

		[DataMember]
		public DataProtectionJobStatus DataJobStatus;

		public override string Identifier => null;

		public override string FileName => null;

		public event Action OnConsentStatusChanged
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

		public void UpdateJobStatus(DataProtectionJobStatus status)
		{
		}

		public void ClearJobStatus()
		{
		}

		public bool HasJobStatus(DataProtectionJobStatus status)
		{
			return false;
		}

		public void SetAge(int value)
		{
		}

		public void SetATTAuthorizationStatus(ATTrackingManagerAuthorizationStatus status)
		{
		}

		public bool HasAgeData()
		{
			return false;
		}

		public bool IsConsentGiven()
		{
			return false;
		}

		public int GetAge()
		{
			return 0;
		}

		public void SetConsent(ConsentStatus status)
		{
		}
	}
}
