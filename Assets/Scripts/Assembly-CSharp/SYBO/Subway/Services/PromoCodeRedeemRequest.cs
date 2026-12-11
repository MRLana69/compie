using System;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class PromoCodeRedeemRequest
	{
		public string Code;

		public int Platform;

		public static int GetPromoCodePlatform()
		{
			return 0;
		}
	}
}
