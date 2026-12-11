using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TournamentMetaPlayer : MetaPlayer
	{
		public TournamentScoreSet scores;

		public string CurrentBracket { get; set; }

		public string PastBracket { get; set; }

		public int GetMultiplier()
		{
			return 0;
		}

		public string GetCharacterId()
		{
			return null;
		}

		public void SetScoreMetadata(TopRunScoreMetadata scoreMetadata)
		{
		}

		public static PlayerMetaData[] ConvertToMetadataArray(TopRunScoreMetadata scoreMetadata)
		{
			return null;
		}

		public string GetBoardId()
		{
			return null;
		}
	}
}
