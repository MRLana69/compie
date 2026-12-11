using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Meta
{
	public class DebugInGameSettings
	{
		private const string StagingService = "subway-staging";

		private const string ProdService = "subway-prod";

		private const string DevService = "subway-dev";

		public MetaServer MetaServer;

		public GameDataType GameDataType;

		public TutorialDebugState TutorialState;

		public string Experiment;

		[SerializeField]
		public bool DisablePauseOnFocusLoss;

		[SerializeField]
		public bool EnableRouteTestInEditor;

		[SerializeField]
		public bool EnableContentTesting;

		public bool EnableFallbackCharacters;

		[SerializeField]
		public List<string> InjectedPromotionCharacters;

		[SerializeField]
		public List<string> InjectedPromotionBoards;

		public string GetMetaServerKeyOverride(string current)
		{
			return null;
		}
	}
}
