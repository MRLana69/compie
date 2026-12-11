using System;
using System.Collections.Generic;
using SYBO.Subway.App;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class MailClaimResponse : RestResponse
	{
		public List<RewardItemData> Attachments;
	}
}
