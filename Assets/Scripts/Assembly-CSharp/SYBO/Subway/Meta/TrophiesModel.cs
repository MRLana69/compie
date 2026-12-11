using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TrophiesModel : ModelBase
	{
		public const string FilePath = "trophies.json";

		[DataMember]
		public List<string> TrophiesEarned;

		public override string Identifier => null;

		public override string FileName => null;

		public void AddTrophy(string trophy)
		{
		}

		public void RemoveTrophy(string trophy)
		{
		}

		public bool IsSetComplete(List<string> trophySet)
		{
			return false;
		}

		public List<bool> CheckTrophySet(List<string> trophySet)
		{
			return null;
		}

		public int CountEarnedTrophies(List<string> trophySet)
		{
			return 0;
		}

		public void RemoveTrophySet(List<string> trophySet)
		{
		}

		public List<string> GetMissingTrophies(List<string> trophySet)
		{
			return null;
		}
	}
}
