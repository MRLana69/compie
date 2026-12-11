using SYBO.Components.Logging;

namespace SYBO.Components.ComponentsManager
{
	public class ComponentsManagerLogCategory : LogCategory
	{
		public ComponentsManagerLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
