using System;
using UnityEngine;

namespace SYBO.CrossPromo.Data;

public abstract class RendererData<T> where T : UnityEngine.Object
{
	private Action _onSuccess;

	private Action<string> _onError;

	public void PreparePlayer(T player, Action success, Action<string> error)
	{
	}

	protected void OnPlayerPrepared()
	{
	}

	protected void OnPrepareError(string msg)
	{
	}

	protected abstract void PrepareInternal(T player);

	public virtual void Destroy()
	{
	}
}
