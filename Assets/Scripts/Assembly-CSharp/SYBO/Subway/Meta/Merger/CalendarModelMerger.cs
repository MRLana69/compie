using SYBO.Subway.Meta.Models.Calendar;

namespace SYBO.Subway.Meta.Merger
{
	public class CalendarModelMerger : ModelMerger<CalendarModel>
	{
		public override void MergeInner(CalendarModel source, CalendarModel other, MergeGameSnapshot gameSnapshot)
		{
		}

		private void MergeCalendarStates(CalendarInstanceData source, CalendarInstanceData other)
		{
		}
	}
}
