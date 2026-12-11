using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class IAPPurchasesService : AppServiceBase
	{
		public IAPPurchasesService()
			: base(null)
		{
		}

		public Task<IAPValidateResponse> ValidateIAPPurchase(IAPValidateRequest data)
		{
			return null;
		}
	}
}
