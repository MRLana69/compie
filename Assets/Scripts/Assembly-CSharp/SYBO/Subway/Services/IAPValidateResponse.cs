using System;
using SYBO.Subway.App;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class IAPValidateResponse : RestResponse
	{
		public string ProductId;

		[NonSerialized]
		public PurchaseError PurchaseError;
	}
}
