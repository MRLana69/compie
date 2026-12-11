using System.Collections.Generic;
using SYBO.Subway.App;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Services
{
	public class PromoCodeRedeemResponse : RestResponse
	{
		public List<RewardItemData> Attachments;
	}
}
