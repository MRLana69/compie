using System;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Subway.App
{
	public class AppClientTime
	{
		[CompilerGenerated]
		private Action m_OnTimeChanged;

		private FileStorage _storage;

		private Log _logger;

		public DateTime Now => default;

		public DateTime Today => default;

		internal IDateTimeClock Clock { get; set; }

		public event Action OnTimeChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		internal AppClientTime()
		{
		}
	}
}
