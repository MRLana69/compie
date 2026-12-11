using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	public class DefaultEventsConfigurationData
	{
		[DataMember]
		public string DailyEventsGroupId;

		[DataMember]
		public string CharacterThursdayEventId;
	}
}
