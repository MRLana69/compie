using System.Runtime.Serialization;

namespace System.Text.RegularExpressions;

[Serializable]
public class RegexMatchTimeoutException : TimeoutException, ISerializable
{
	private string regexInput;

	private string regexPattern;

	private TimeSpan matchTimeout;

	public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout)
	{
	}

	public RegexMatchTimeoutException()
	{
	}

	protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
	{
	}

	private void Init()
	{
	}

	private void Init(string input, string pattern, TimeSpan timeout)
	{
	}
}
