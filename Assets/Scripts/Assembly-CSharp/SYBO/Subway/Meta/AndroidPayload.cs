using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	internal class AndroidPayload
	{
		[DataMember]
		public string json;
	}
}
