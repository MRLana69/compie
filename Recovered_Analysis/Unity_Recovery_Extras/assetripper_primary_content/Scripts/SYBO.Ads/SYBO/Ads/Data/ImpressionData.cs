using System;

namespace SYBO.Ads.Data;

[Serializable]
public class ImpressionData
{
	public long AdDisplayTimeMS;

	public string AuctionId;

	public string AdUnit;

	public string AdNetwork;

	public string InstanceName;

	public string InstanceId;

	public string Country;

	public string Placement;

	public double? Revenue;

	public string Precision;

	public string Ab;

	public string SegmentName;

	public double? LifetimeRevenue;

	public string EncryptedCPM;

	public int? ConversionValue;

	public string AllData;

	public override string ToString()
	{
		return null;
	}
}
