using System;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class DataProcessingJob
	{
		public DataProcessingJobKind Kind;

		public DataProcessingJobState State;

		public string Url;

		public DateTime createdAt;

		public DateTime endedAt;
	}
}
