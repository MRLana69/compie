using System;
using System.Collections.Generic;
using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway
{
	public class HoverboardLoader
	{
		private AbstractAssetLoaderGroup _loader;

		private Action _onSuccess;

		private Action _onFailed;

		private string _boardId;

		private string[] _upgradeIds;

		private BoardPurpose _purpose;

		public BoardController BoardController { get; private set; }

		public List<BoardUpgradeConfig> BoardUpgradeConfigs { get; private set; }

		public HoverboardLoader(string boardId, BoardPurpose purpose, string[] upgradeIds, Action onSuccess, Action onFailed = null)
		{
		}

		public BoardController InstantiateAt(Transform modelParent)
		{
			return null;
		}

		public void SetCallbacks(Action success, Action failed)
		{
		}

		public void Load()
		{
		}

		public void Release()
		{
		}

		public List<BoardUpgradeConfig> GetLoadedUpgradeConfigs(string[] upgradeIds)
		{
			return null;
		}

		public static string UpgradeConfigId(string hoverboardId, string upgradeId)
		{
			return null;
		}

		public static string BoardPrefabId(string hoverboardId, BoardPurpose purpose)
		{
			return null;
		}

		private static string BoardPrefabId(string hoverboardId, string purpose)
		{
			return null;
		}

		private void HandleOnSuccess()
		{
		}

		private void HandleOnFailure()
		{
		}

		private void StoreLoadedBoard()
		{
		}

		private void StoreLoadedUpgradeConfigs()
		{
		}

		public string GetFirstFailed()
		{
			return null;
		}
	}
}
