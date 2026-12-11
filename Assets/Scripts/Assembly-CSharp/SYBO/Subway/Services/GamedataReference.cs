using System;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class GamedataReference
	{
		public string Reference;

		public string Version;

		public string Branch;

		public string Experiment;

		public DateTime LastModified;
	}
}
