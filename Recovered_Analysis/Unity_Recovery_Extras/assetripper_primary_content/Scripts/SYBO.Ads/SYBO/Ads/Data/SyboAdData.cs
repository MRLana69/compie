using System;
using UnityEngine;

namespace SYBO.Ads.Data;

public class SyboAdData<T> : IDisposable where T : UnityEngine.Object
{
	public T Asset { get; set; }

	public string AssetPath { get; set; }

	public string StoreURL { get; set; }

	public virtual bool IsValid()
	{
		return false;
	}

	public virtual void Dispose()
	{
	}
}
