using System.Collections.Generic;

namespace Facebook.Unity;

internal class PurchasesResult : ResultBase, IPurchasesResult, IResult
{
	public IList<Purchase> Purchases { get; private set; }

	public PurchasesResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
