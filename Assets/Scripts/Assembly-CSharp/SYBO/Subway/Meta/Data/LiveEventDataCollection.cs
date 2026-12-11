using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class LiveEventDataCollection
	{
		[DataMember]
		public DefaultEventsConfigurationData DefaultEvents;

		[DataMember]
		[ReferenceableDictionary]
		public Dictionary<string, LiveEventData> Events;

		public LiveEventData GetLiveEventData(string id)
		{
			return null;
		}
	}
}
