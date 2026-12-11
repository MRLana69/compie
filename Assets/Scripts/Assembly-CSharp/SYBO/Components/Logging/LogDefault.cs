namespace SYBO.Components.Logging
{
	public class LogDefault : LogCategory
	{
		public LogDefault(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
