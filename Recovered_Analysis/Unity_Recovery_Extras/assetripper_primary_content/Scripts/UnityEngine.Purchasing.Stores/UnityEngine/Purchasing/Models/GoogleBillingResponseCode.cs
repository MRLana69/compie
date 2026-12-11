namespace UnityEngine.Purchasing.Models;

internal enum GoogleBillingResponseCode
{
	Ok = 0,
	UserCanceled = 1,
	ServiceUnavailable = 2,
	DeveloperError = 5,
	FatalError = 6,
	ItemAlreadyOwned = 7
}
