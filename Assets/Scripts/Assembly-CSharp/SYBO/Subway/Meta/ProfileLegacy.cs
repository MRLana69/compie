using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacy
	{
		[DataMember]
		public ProfileLegacyState LegacyProfile;

		[DataMember]
		public ProfileLegacyDataConsent DataConsent;

		[DataMember]
		public string Region;

		[DataMember]
		public bool MusicEnabled;

		[DataMember]
		public bool SoundEffectsEnabled;

		[DataMember]
		public bool RemindersEnabled;

		[DataMember]
		public bool TopRunFriendsVisible;

		[DataMember]
		public bool DidShowRestoreProgressOverlay;

		[DataMember]
		public string SelectedCityID;

		[DataMember]
		public string NewFeaturedCityPopupShownForID;

		[DataMember]
		public string SavedRemoteHash;
	}
}
