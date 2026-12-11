using System.Collections.Generic;

namespace Facebook.Unity;

internal class PayloadResult : ResultBase, IPayloadResult, IResult
{
	public IDictionary<string, string> Payload { get; private set; }

	public PayloadResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
