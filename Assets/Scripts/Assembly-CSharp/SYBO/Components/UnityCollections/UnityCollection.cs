using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Components.UnityCollections
{
	public abstract class UnityCollection : ScriptableObject
	{
	}
	public abstract class UnityCollection<T> : UnityCollection where T : UnityEngine.Object
	{
		[SerializeField]
		protected List<T> _loadedAssets;

		public T DefaultAsset;

		public UnityCollectionConfiguration Configuration;

		public ReadOnlyCollection<T> LoadedAssets => null;

		public Type GetAssetType()
		{
			return null;
		}

		public virtual T GetAsset(string name)
		{
			return null;
		}

		public virtual bool TryGetAsset(string name, out T asset)
		{
			asset = null;
			return false;
		}

		public int Count()
		{
			return 0;
		}
	}
}
