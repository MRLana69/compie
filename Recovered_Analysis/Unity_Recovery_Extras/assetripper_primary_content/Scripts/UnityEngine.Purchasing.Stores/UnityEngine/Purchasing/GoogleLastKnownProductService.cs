using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GoogleLastKnownProductService : IGoogleLastKnownProductService
{
	private string m_LastKnownProductId;

	private GooglePlayProrationMode? m_LastKnownProrationMode;

	public string GetLastKnownProductId()
	{
		return null;
	}

	public void SetLastKnownProductId(string lastKnownProductId)
	{
	}

	public GooglePlayProrationMode? GetLastKnownProrationMode()
	{
		return null;
	}

	public void SetLastKnownProrationMode(GooglePlayProrationMode? lastKnownProrationMode)
	{
	}
}
