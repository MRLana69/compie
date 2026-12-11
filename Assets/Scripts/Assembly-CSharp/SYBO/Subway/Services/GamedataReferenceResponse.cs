using System;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class GamedataReferenceResponse : BaseResponse
	{
		public GameDataReferenceGroup[] ReferenceCollection;
	}
}
