using System;
using System.Collections.Generic;
using SYBO.Vendor.BetterStreamingAssets;

namespace SYBO.Core.Settings;

public class SettingsReaderStreamingAssets : SettingsReader
{
	private readonly ISettingsSerializer _serializer;

	private readonly IAssetReader _reader;

	public SettingsReaderStreamingAssets(ISettingsSerializer serializer, IAssetReader reader)
	{
	}

	public override (T, List<Exception>) ReadWithExceptions<T>()
	{
		return default;
	}

	public override bool HasContainer<T>()
	{
		return false;
	}
}
