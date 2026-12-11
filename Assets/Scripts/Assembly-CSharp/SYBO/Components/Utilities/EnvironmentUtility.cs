namespace SYBO.Components.Utilities
{
	public class EnvironmentUtility
	{
		public const ActiveTargetPlatform ActiveTargetPlatform = global::SYBO.Components.Utilities.ActiveTargetPlatform.Android;

		public const string ActiveTargetPlatformString = "android";

		public static bool IsMainThread => false;

		public static bool IsRunningUnitTests => false;

		public static string BuildNumber => null;

		public static string Workspace => null;

		public static string Path => null;

		public static string GitCommit => null;

		public static string GitBranch => null;

		public static bool IsBatchMode()
		{
			return false;
		}

		public static bool HasEnvironmentVariable(string name)
		{
			return false;
		}

		public static string GetEnvironmentVariable(string name)
		{
			return null;
		}

		public static void SetEnvironmentVariable(string name, string value)
		{
		}
	}
}
