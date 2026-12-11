using System;
using System.Collections.Generic;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class SkuDetailsResponseConsolidator : ISkuDetailsResponseConsolidator
{
	private int m_NumberReceivedCallbacks;

	private Action<ISkuDetailsQueryResponse> m_OnSkuDetailsResponseConsolidated;

	private ISkuDetailsQueryResponse m_Responses;

	internal SkuDetailsResponseConsolidator(Action<ISkuDetailsQueryResponse> onSkuDetailsResponseConsolidated)
	{
	}

	public void Consolidate(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> skuDetails)
	{
	}
}
