using System.Collections.Generic;

namespace SYBO.Subway
{
	public interface IMultiplierProvider
	{
		IReadOnlyList<AddedScoreMultiplier> GetMultipliers(string id);
	}
}
