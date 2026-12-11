using System.Threading;
using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class MailBoxService : AppServiceBase
	{
		public MailBoxService()
			: base(null)
		{
		}

		public Task<MailResponse> GetMail(CancellationToken ct)
		{
			return null;
		}

		public Task<BaseResponse> ReadMail(MailRequest data)
		{
			return null;
		}

		public Task<MailClaimResponse> ClaimMail(MailRequest data)
		{
			return null;
		}
	}
}
