using System;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class DataProcessingResponse : BaseResponse
	{
		public DataProcessingJob Job;
	}
}
