using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class UnsubmittedScore
	{
		[DataMember]
		public long Score;

		[DataMember]
		public DateTime ScoreDate;

		[DataMember]
		public PlayerMetaData[] Metadata;
	}
}
