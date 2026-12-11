using System.Collections.Generic;

public class SingularAdData : Dictionary<string, object>
{
	private readonly string[] RequiredParams;

	public SingularAdData(string adPlatform, string currency, double revenue)
	{
	}

	public SingularAdData WithNetworkName(string networkName)
	{
		return null;
	}

	public SingularAdData WithAdType(string adType)
	{
		return null;
	}

	public SingularAdData WithAdGroupType(string adGroupType)
	{
		return null;
	}

	public SingularAdData WithImpressionId(string impressionId)
	{
		return null;
	}

	public SingularAdData WithAdPlacmentName(string adPlacementName)
	{
		return null;
	}

	public SingularAdData WithAdUnitId(string adUnitId)
	{
		return null;
	}

	public SingularAdData WithAdUnitName(string adUnitName)
	{
		return null;
	}

	public SingularAdData WithAdGroupId(string adGroupId)
	{
		return null;
	}

	public SingularAdData WithAdGroupName(string adGroupName)
	{
		return null;
	}

	public SingularAdData WithAdGroupPriority(string adGroupPriority)
	{
		return null;
	}

	public SingularAdData WithPrecision(string precision)
	{
		return null;
	}

	private void SetValue(string key, object value)
	{
	}

	public bool HasRequiredParams()
	{
		return false;
	}
}
