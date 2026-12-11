using System;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class DeleteDataRequest
	{
		public string Idfa;

		public string Gaid;

		public DeleteDataRequest(string id)
		{
		}
	}
}
