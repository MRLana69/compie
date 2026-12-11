using System;
using System.Collections.Generic;
using SYBO.Core.Logging;

namespace SYBO.Ads.Data;

[Serializable]
public class AdUserData
{
	private const int SafeAgeForAdvertisingNonCoppa = 16;

	private const int MinimumConsentingAge = 13;

	private const string CustomParamKeyConsent = "consentGiven";

	public readonly Dictionary<string, object> ClientCustomParameters;

	private bool _explicitConsent;

	public string UserId { get; private set; }

	public int Level { get; private set; }

	public int Age { get; private set; }

	public int NumberOfIAPs { get; private set; }

	public bool IsPaying => false;

	public bool ForceCOPPAOnlyConfiguration { get; set; }

	public bool ConsentGiven
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public DateTime UserCreationDate { get; private set; }

	public long UserCreationDateUnixTimestamp => 0L;

	protected Dictionary<string, object> AllCustomParameters => null;

	public AdUserData(string userId, int level, int age, int numberOfIAPs, bool explicitConsentGiven, DateTime userCreationDate, Dictionary<string, object> customParameters)
	{
	}

	public AdUserData(string userId, int level, int age, int numberOfIAPs, bool explicitConsentGiven, DateTime userCreationDate)
	{
	}

	public AdUserData(AdUserData other, Dictionary<string, object> customParams)
	{
	}

	public bool Validate(Log logger)
	{
		return false;
	}

	public bool IsCoppaUser()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
