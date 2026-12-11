using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class AmazonReceiptJson
	{
		[DataMember]
		public string ReceiptId;

		[DataMember]
		public string Sku;

		[DataMember]
		public string ItemType;

		[DataMember]
		public string PurchaseDate;

		[DataMember]
		public string UserId;
	}
}
