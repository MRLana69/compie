using System.Collections.Generic;

namespace SYBO.UserAttribution.Singular.Provider;

internal class EventData : TrackingData
{
	public string EventName;

	public Dictionary<string, object> EvData;
}
