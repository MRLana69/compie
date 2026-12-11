using System.Collections.Generic;

namespace Facebook.Unity;

internal class CatalogResult : ResultBase, ICatalogResult, IResult
{
	public IList<Product> Products { get; private set; }

	public CatalogResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
