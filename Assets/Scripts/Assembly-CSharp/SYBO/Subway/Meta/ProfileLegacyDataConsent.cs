using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyDataConsent
	{
		[DataMember]
		public int BirthYear;

		[DataMember]
		public int BirthMonth;

		[DataMember]
		public int Age;

		[DataMember]
		public DateTime RegistrationDate;

		[DataMember]
		public ConsentStatus Consent;
	}
}
