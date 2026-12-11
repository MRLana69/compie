using SYBO.Components.Logging;

namespace SYBO.Components.Native
{
	public class NativeLogCategory : LogCategory
	{
		public NativeLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
