using System.Collections.Generic;
using System.Net;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class PromoCodeRedeemResult
	{
		public List<RewardItemData> Attachments;

		public PromoCodeResultCode Result;

		public static PromoCodeRedeemResult AsFailure(HttpStatusCode code)
		{
			return null;
		}

		public string GetMessage()
		{
			return null;
		}

		private static PromoCodeResultCode ToCode(int code)
		{
			return PromoCodeResultCode.Success;
		}
	}
}
