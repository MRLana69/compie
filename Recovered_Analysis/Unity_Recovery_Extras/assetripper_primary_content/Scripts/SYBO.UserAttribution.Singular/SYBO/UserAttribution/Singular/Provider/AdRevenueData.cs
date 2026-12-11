using System.Collections.Generic;

namespace SYBO.UserAttribution.Singular.Provider;

internal class AdRevenueData : TrackingData
{
	public string MediationName;

	public string CurrencyCode;

	public float Revenue;

	public Dictionary<string, object> ImpressionData;
}
