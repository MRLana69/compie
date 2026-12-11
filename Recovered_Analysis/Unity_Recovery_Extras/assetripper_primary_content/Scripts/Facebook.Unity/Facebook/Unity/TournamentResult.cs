using System.Collections.Generic;

namespace Facebook.Unity;

internal class TournamentResult : ResultBase, ITournamentResult, IResult
{
	public string TournamentId { get; private set; }

	public string ContextId { get; private set; }

	public int EndTime { get; private set; }

	public string TournamentTitle { get; private set; }

	public IDictionary<string, string> Payload { get; private set; }

	internal TournamentResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
