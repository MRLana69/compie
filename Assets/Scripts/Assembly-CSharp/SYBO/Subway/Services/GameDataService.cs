using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class GameDataService : AppServiceBase
	{
		private const string EndPoint = "https://gamedata-reference.tower.sybo.net/v1.0/subway/latest.json";

		private const string ResponseToObjectFormat = "{{ \"{0}\": {1}}}";

		public GameDataService()
			: base(null)
		{
		}

		public Task<GamedataReferenceResponse> GetLatestGamedataReferences()
		{
			return null;
		}

		private GamedataReferenceResponse TransformToReferenceData(string rawData)
		{
			return null;
		}

		private int SortGroups(GameDataReferenceGroup x, GameDataReferenceGroup y)
		{
			return 0;
		}
	}
}
