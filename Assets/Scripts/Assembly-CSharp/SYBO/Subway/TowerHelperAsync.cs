using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Components.Json;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Data;
using SYBO.Tower;

namespace SYBO.Subway
{
	[Serializable]
	public class TowerHelperAsync
	{
		private static TowerHelperAsync _instance;

		private DefaultTowerService _service;

		private CancellationTokenSource _refreshCancellationToken;

		private bool _dataUpdatedNeeded;

		private JsonDict _gamedataObjects;

		private Log _logger;

		public static TowerHelperAsync Instance => null;

		public HttpClient HttpClient { get; private set; }

		public ClientManifest Manifest { get; private set; }

		public bool DataVersionFileLoaded { get; private set; }

		public bool DataReady { get; private set; }

		public ClientExperiment Experiment { get; private set; }

		public ClientManifestOverrideHandler ClientManifestOverrideHandler { get; }

		public string MetaServiceUrl => null;

		private TowerHelperAsync()
		{
		}

		public void Initialize(HttpClient httpClient)
		{
		}

		public GamedataReferenceIdentifier GetGamedataReferenceIdentifier()
		{
			return null;
		}

		public Task SetupClientManifest(string experiment, string variant)
		{
			return null;
		}

		public Task LoadInitialGameData()
		{
			return null;
		}

		public Task<SubwayGameData> ReloadAndApplyGameData()
		{
			return null;
		}

		public Task<GamedataObjects> LoadGameData()
		{
			return null;
		}

		public void DeserializedAndApplyFirstTimeData()
		{
		}

		public Task<SubwayGameData> DeserializeGameDataAndApply(GamedataObjects gameDataObjects)
		{
			return null;
		}

		private SubwayGameData DeserializeAndApply(JsonDict dict)
		{
			return null;
		}

		public Task<JsonDict> ParseRawData(GamedataObjects Dataset)
		{
			return null;
		}

		private Task<(string, object)> ReadAndDeserializeDataSetEntry(GamedataObject entry)
		{
			return null;
		}

		public SubwayGameData DeserializeData(JsonDict data)
		{
			return null;
		}

		private string GetGameDataHash()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		public void SetupManifestAndLoadGameData(string experiment, string variant)
		{
		}
	}
}
