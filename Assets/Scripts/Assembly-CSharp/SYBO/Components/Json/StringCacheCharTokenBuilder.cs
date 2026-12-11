namespace SYBO.Components.Json
{
	public class StringCacheCharTokenBuilder
	{
		public int position;

		public long key;

		public bool AddKey(char ch)
		{
			return false;
		}

		public long GetKey()
		{
			return 0L;
		}

		public bool HasKey()
		{
			return false;
		}
	}
}
