using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class AmazonPayload
	{
		[DataMember]
		public AmazonReceiptJson ReceiptJson;

		[DataMember]
		public string UserId;
	}
}
