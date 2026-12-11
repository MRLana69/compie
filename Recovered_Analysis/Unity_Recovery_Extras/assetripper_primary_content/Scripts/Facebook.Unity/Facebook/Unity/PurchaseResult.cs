namespace Facebook.Unity;

internal class PurchaseResult : ResultBase, IPurchaseResult, IResult
{
	public Purchase Purchase { get; private set; }

	public PurchaseResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
