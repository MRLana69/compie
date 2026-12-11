using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.Utilities
{
	[ExecuteInEditMode]
	public class AssetLoader : ScriptableObject
	{
		protected static bool CanUpdateAssets => false;
	}
	public class AssetLoader<T, Loader> : AssetLoader where T : Object where Loader : AssetLoader<T, Loader>
	{
		[HideInInspector]
		public UnityEvent OnAssetsChanged;

		[SerializeField]
		protected string[] _assetPaths;

		[HideInInspector]
		[SerializeField]
		protected List<T> _includedAssets;

		[HideInInspector]
		[SerializeField]
		protected List<AssetInfo> _assetInfo;

		private static Loader _instance;

		public static bool HasInstance => false;

		private static string LoaderPath => null;

		private static string LoaderName => null;

		public static Loader Instance => null;

		public List<T> LoadAssets()
		{
			return null;
		}

		private void SetIncludedAssets(List<T> value)
		{
		}
	}
}
