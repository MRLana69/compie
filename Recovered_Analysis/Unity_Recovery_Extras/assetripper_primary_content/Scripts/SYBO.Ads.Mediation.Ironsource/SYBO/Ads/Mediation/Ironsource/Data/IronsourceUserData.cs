using System;
using System.Collections.Generic;
using SYBO.Ads.Data;

namespace SYBO.Ads.Mediation.Ironsource.Data;

public class IronsourceUserData : AdUserData
{
	public IronsourceUserData(string userId, int level, int age, int numberOfIAPs, bool explicitConsentGiven, DateTime userCreationDate, Dictionary<string, object> customParameters)
		: base(null, 0, 0, 0, explicitConsentGiven: false, default, null)
	{
	}

	public IronsourceUserData(string userId, int level, int age, int numberOfIAPs, bool explicitConsentGiven, DateTime userCreationDate)
		: base(null, 0, 0, 0, explicitConsentGiven: false, default, null)
	{
	}

	public IronsourceUserData(AdUserData other, Dictionary<string, object> customParams)
		: base(null, 0, 0, 0, explicitConsentGiven: false, default, null)
	{
	}

	public IronsourceUserData(AdUserData other)
		: base(null, 0, 0, 0, explicitConsentGiven: false, default, null)
	{
	}

	public IronSourceSegment GenerateSegment()
	{
		return null;
	}
}
