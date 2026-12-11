using SYBO.Components.Logging;

namespace SYBO.Components.Compression
{
	public class CompressionLogCategory : LogCategory
	{
		public CompressionLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
