using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class TopRunService : AppServiceBase
	{
		protected override string ServiceVersion => null;

		public TopRunService()
			: base(null)
		{
		}

		public Task<TournamentResponse> CreateTournamentGroup(TournamentRequest data)
		{
			return null;
		}

		public Task<TournamentResponse> GetTournamentGroup()
		{
			return null;
		}
	}
}
