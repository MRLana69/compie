namespace SYBO.Subway.Analytics
{
	public class SelectedMusicChangedDataEvent : AnalyticsDataEvent
	{
		private const string SelectedSongIdKey = "selected_song_id";

		public SelectedMusicChangedDataEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string id)
		{
			return null;
		}
	}
}
