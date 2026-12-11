namespace SYBO.Subway
{
	public class UserWarning
	{
		public string Header;

		public string Description;

		public string ImageKey;

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		protected bool Equals(UserWarning other)
		{
			return false;
		}
	}
}
