using SYBO.Ads.Utility;

namespace SYBO.Ads.Services;

public abstract class BaseAdService : BaseService<AdRequest, AdResponse>, IInstanceValidator
{
	public abstract bool IsValidInstance();

	protected override void OnStartRequest(AdRequest request)
	{
	}

	protected override bool IsRequestCompleted(AdRequest request)
	{
		return false;
	}
}
