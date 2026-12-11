using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.UserAttribution.Utility;

public static class Utils
{
	private static string AndroidClassName;

	private static TaskCompletionSource<bool> _appOpenTask;

	public static bool ApplicationCanOpenUrl(string URL)
	{
		return false;
	}

	public static Task<bool> ApplicationOpenUrl(string URL)
	{
		return null;
	}

	public static T FindValidInstance<T>(Log logger, params object[] constructorArguments) where T : class, IInstanceValidator
	{
		return null;
	}
}
