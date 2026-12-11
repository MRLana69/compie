using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public abstract class MetaPlayer : BaseMetaPlayer
	{
		protected const string MultiplierKey = "multiplier";

		protected const string CharacterKey = "character";

		protected const string BoardKey = "board";

		public string Name;

		public string ProfilePictureUrl;

		public string uid;

		public bool IsMe { get; set; }

		public int FakeDataIndex { get; set; }

		public string GetName()
		{
			return null;
		}

		public string GetProfilePictureUrl()
		{
			return null;
		}

		public string GetProfilePictureId()
		{
			return null;
		}
	}
}
