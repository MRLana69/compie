namespace SYBO.Components.Logging
{
	public class LogSystemLogCategory : LogCategory
	{
		public LogSystemLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
