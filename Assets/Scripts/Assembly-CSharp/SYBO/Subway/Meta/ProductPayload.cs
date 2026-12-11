using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProductPayload
	{
		[DataMember]
		public string Store;

		[DataMember]
		public string TransactionID;

		[DataMember]
		public string Payload;
	}
}
