using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class CalendarDataCollection
	{
		public CalendarData[] Calendars;

		public CalendarData GetById(string calendarId)
		{
			return null;
		}
	}
}
