using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	public abstract class GroupedAssetLoader<T, Loader> : AssetLoader<T, Loader> where T : UnityEngine.Object where Loader : AssetLoader<T, Loader>
	{
		public Action<string, List<T>> OnNeedPopupForAssetSelection;

		public T GetGroupAsset(string groupName)
		{
			return null;
		}

		protected abstract string GetGroup(T asset);
	}
}
