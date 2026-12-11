using System;

namespace Kiloo.Common.Ads
{
	public class AdProviderInfo : IComparable<AdProviderInfo>
	{
		public float weight { get; set; }

		public int priority { get; set; }

		public string providerID { get; set; }

		public string providerTier { get; set; }

		public int CompareTo(AdProviderInfo other)
		{
			return 0;
		}
	}
}
