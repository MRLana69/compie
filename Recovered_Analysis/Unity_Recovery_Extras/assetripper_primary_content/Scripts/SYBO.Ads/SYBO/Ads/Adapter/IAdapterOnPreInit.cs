using SYBO.Ads.Data;

namespace SYBO.Ads.Adapter;

public interface IAdapterOnPreInit
{
	void OnPreInit(AdUserData userData);
}
