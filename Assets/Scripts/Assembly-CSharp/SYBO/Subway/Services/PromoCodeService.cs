using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class PromoCodeService : AppServiceBase
	{
		public PromoCodeService()
			: base(null)
		{
		}

		public Task<PromoCodeRedeemResponse> RedeemPromoCode(string code)
		{
			return null;
		}
	}
}
