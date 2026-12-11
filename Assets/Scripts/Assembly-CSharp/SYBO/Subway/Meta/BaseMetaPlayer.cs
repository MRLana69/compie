using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public abstract class BaseMetaPlayer
	{
		protected const string ScoreKey = "score";

		public PlayerMetaData[] Metadata;

		protected PlayerMetaData FindDataEntry(string key)
		{
			return null;
		}

		protected PlayerMetaData GetOrCreateDataEntry(string key)
		{
			return null;
		}

		protected void SetData(string key, string value)
		{
		}

		public virtual void SetScore(long score)
		{
		}

		public virtual long GetScore()
		{
			return 0L;
		}
	}
}
