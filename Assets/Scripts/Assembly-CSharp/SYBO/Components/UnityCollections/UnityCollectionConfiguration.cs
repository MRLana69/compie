using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UnityCollections
{
	[Serializable]
	public class UnityCollectionConfiguration
	{
		public List<UnityEngine.Object> IncludeAssets;

		public List<string> IncludeFolders;

		public List<string> ExcludeFolders;

		public bool ClearOnReload;

		public bool SortOnReload;

		public bool UseIncludeAndExcludeFolders;

		public T[] FindConfiguredAssetsOfType<T>() where T : UnityEngine.Object
		{
			return null;
		}
	}
}
