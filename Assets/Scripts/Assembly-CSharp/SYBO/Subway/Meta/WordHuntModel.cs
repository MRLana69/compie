using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class WordHuntModel : ModelBase
	{
		public const string FilePath = "word_hunt.json";

		[DataMember]
		public DateTime LastCheckedDate;

		[DataMember]
		public int CurrentStreak;

		[DataMember]
		public int CurrentLetterIndex;

		public override string Identifier => null;

		public override string FileName => null;

		public void IncrementLetterIndex()
		{
		}

		public void IncrementStreak()
		{
		}

		public void SetCurrentWord(string word, DateTime dateTime)
		{
		}
	}
}
