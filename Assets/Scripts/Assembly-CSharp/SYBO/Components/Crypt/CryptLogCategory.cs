using SYBO.Components.Logging;

namespace SYBO.Components.Crypt
{
	public class CryptLogCategory : LogCategory
	{
		public CryptLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}
