using SYBO.Components.Logging;

namespace SYBO.Components.EditorExtensions
{
	public class EditorExtensionsLogCategory : LogCategory
	{
		public EditorExtensionsLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
