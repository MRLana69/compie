using SYBO.Ads.Data;

namespace SYBO.Ads.Adapter;

public interface IAdapterOnPostInit
{
	void OnPostInit(AdUserData userData);
}
