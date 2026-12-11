using System.Collections.Generic;

namespace UnityEngine.Purchasing;

public class ProductCollection
{
	private Dictionary<string, Product> m_IdToProduct;

	private Dictionary<string, Product> m_StoreSpecificIdToProduct;

	private Product[] m_Products;

	private HashSet<Product> m_ProductSet;

	public HashSet<Product> set => null;

	public Product[] all => null;

	internal ProductCollection(Product[] products)
	{
	}

	internal void AddProducts(IEnumerable<Product> products)
	{
	}

	public Product WithID(string id)
	{
		return null;
	}

	public Product WithStoreSpecificID(string id)
	{
		return null;
	}
}
