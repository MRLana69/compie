using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class IdentityModel : ModelBase
	{
		public const string FilePath = "identity.json";

		[NonSerialized]
		public bool IsNewAccount;

		[NonSerialized]
		public bool HasBeenMigratedFromKiloo;

		[DataMember]
		public string ProfileID;

		[DataMember]
		public string Name;

		[DataMember]
		public string ProfilePictureUrl;

		[DataMember]
		public DateTime CreationDate;

		[DataMember]
		public string Device;

		[DataMember]
		public string GameVersion;

		[DataMember]
		public bool NeedsToRefreshToken;

		[DataMember]
		public string PreviousGameVersion;

		public override string Identifier => null;

		public override string FileName => null;

		public void RemoveTokenRefreshRequest()
		{
		}

		public void ClearNameAndProfilePicture()
		{
		}

		public bool HasNameAndProfile()
		{
			return false;
		}

		public void SetNameAndProfilePicture(string name, string profilePictureUrl)
		{
		}
	}
}
