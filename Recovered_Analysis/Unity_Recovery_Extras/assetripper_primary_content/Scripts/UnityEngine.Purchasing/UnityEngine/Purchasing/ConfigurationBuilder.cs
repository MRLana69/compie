using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public class ConfigurationBuilder
{
	private PurchasingFactory m_Factory;

	private HashSet<ProductDefinition> m_Products;

	public bool useCatalogProvider { get; }

	public HashSet<ProductDefinition> products => null;

	internal PurchasingFactory factory => null;

	internal ConfigurationBuilder(PurchasingFactory factory)
	{
	}

	public T Configure<T>() where T : IStoreConfiguration
	{
		return default;
	}

	public static ConfigurationBuilder Instance(IPurchasingModule first, params IPurchasingModule[] rest)
	{
		return null;
	}

	public ConfigurationBuilder AddProduct(string id, ProductType type)
	{
		return null;
	}

	public ConfigurationBuilder AddProduct(string id, ProductType type, IDs storeIDs)
	{
		return null;
	}

	public ConfigurationBuilder AddProduct(string id, ProductType type, IDs storeIDs, IEnumerable<PayoutDefinition> payouts)
	{
		return null;
	}
}
