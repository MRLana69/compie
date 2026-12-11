using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SYBO.CrossPromo.Data;

public abstract class RendererDataAddressable<T, T1> : RendererData<T> where T : Object
{
	public string AssetId;

	protected AsyncOperationHandle<T1> _assetHandle;

	protected override void PrepareInternal(T player)
	{
	}

	protected abstract void OnAddressablePrepared(T player);

	public override void Destroy()
	{
	}
}
