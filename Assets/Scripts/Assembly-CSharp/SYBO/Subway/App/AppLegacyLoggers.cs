using SYBO.Core.Logging;

namespace SYBO.Subway.App
{
	public class AppLegacyLoggers
	{
		private static AppLegacyLoggers _instance;

		public Log Localization;

		public Log Ads;

		public Log Singletons;

		public Log UI;

		public Log UnityCollections;

		public Log AnimationEvents;

		public Log Utilities;

		public Log Validation;

		public Log Meta;

		public Log PoolManager;

		public Log Json;

		public Log EditorExtensions;

		public static AppLegacyLoggers Instance => null;
	}
}
