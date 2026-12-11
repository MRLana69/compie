namespace NaughtyAttributes
{
	public class InfoBoxAttribute : MetaAttribute
	{
		private string text;

		private InfoBoxType type;

		private string visibleIf;

		public string Text => null;

		public InfoBoxType Type => InfoBoxType.Normal;

		public string VisibleIf => null;

		public InfoBoxAttribute(string text, InfoBoxType type = InfoBoxType.Normal, string visibleIf = null)
		{
		}

		public InfoBoxAttribute(string text, string visibleIf)
		{
		}
	}
}
