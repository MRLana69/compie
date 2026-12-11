using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ModelStoredData
	{
		[DataMember]
		public int Version;

		[DataMember]
		public string Data;
	}
}
