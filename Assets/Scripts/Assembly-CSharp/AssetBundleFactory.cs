using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleFactory<T> where T : UnityEngine.Object
{
	private Dictionary<string, int> _requests;

	private Dictionary<string, List<Disposable<T>>> _disposableReferences;

	private bool _isComponent;

	private List<string> _toRemove;

	public bool IsAssetBundleInUse(string assetBundleName)
	{
		return false;
	}

	public void RequestItemInstance(string name, Action<T> onSuccess, bool asynchronous = false)
	{
	}

	private void LoadAssetFromBundles(AssetBundle bundle, string name, Action<T> onSucces)
	{
	}

	private Disposable<T> CreateDisposableObject(string name, T obj)
	{
		return null;
	}

	private IEnumerator LoadAssetFromBundlesAsync(AssetBundle bundle, string name, Action<T> onSucces)
	{
		return null;
	}

	private void HandleOnLateUpdate()
	{
	}
}
