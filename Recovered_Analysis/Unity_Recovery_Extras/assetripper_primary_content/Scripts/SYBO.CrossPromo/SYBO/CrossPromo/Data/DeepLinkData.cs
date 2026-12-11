using System;
using System.Runtime.Serialization;
using SYBO.CrossPromo.Analytics;

namespace SYBO.CrossPromo.Data;

[Serializable]
public class DeepLinkData
{
	[DataMember]
	public string ImpressionId;

	[DataMember]
	public string SourceAppId;

	[DataMember]
	public string CampaignId;

	public DeepLinkData()
	{
	}

	public DeepLinkData(Impression impression)
	{
	}
}
