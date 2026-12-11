using SYBO.UserAttribution.Configuration;
using UnityEngine;

namespace SYBO.UserAttribution.Singular.Configuration;

public class SingularSDKConfiguration : ProviderConfiguration
{
	[SerializeField]
	private string _singularApiKey;

	[SerializeField]
	private string _singularApiSecret;

	public string APIKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string APISecret
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
