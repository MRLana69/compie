namespace SYBO.Subway
{
	public class GamedataReferenceIdentifier
	{
		private const string SHA1Pattern = "^[a-fA-F0-9]{40}$";

		private const string DefaultBranch = "master";

		public string Branch { get; }

		public string Version { get; }

		public string Reference { get; }

		public string Experiment { get; }

		public static GamedataReferenceIdentifier Empty => null;

		public GamedataReferenceIdentifier(string reference, string version)
		{
		}

		private static bool IsValidSHA1(string s)
		{
			return false;
		}

		public static bool IsValid(string s)
		{
			return false;
		}

		public static GamedataReferenceIdentifier Default(string version)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public static bool Equals(GamedataReferenceIdentifier a, GamedataReferenceIdentifier b)
		{
			return false;
		}
	}
}
