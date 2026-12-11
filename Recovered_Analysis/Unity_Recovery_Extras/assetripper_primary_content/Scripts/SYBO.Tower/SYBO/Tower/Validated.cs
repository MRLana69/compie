using System.IO;
using System.Threading.Tasks;

namespace SYBO.Tower;

public static class Validated
{
	public static Task<T> DeserializeAndDispose<T>(Task<Stream> task) where T : IValidatable
	{
		return null;
	}

	public static Task<(T, Stream)> DeserializeAndRewind<T>(Task<Stream> task) where T : IValidatable
	{
		return null;
	}

	public static Task<(string, Stream)> HashAndRewind(Task<Stream> task)
	{
		return null;
	}

	public static (string, Stream) HashAndRewind(Stream stream)
	{
		return default;
	}

	private static string CalculateSHA1(Stream stream)
	{
		return null;
	}
}
