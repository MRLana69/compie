using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Analytics
{
	[Serializable]
	public class AnalyticsSampleConfiguration
	{
		[DataMember]
		public bool DidSampleRun;

		[DataMember]
		public int SampleValue;

		[DataMember]
		public bool IsIAPConverted;

		public void Clear()
		{
		}
	}
}
