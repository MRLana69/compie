using System;
using System.Collections.Generic;
using UnityEngine.Bindings;

namespace UnityEngine;

[VisibleToOtherModules]
internal sealed class AssetFileNameExtensionAttribute : Attribute
{
	private readonly string preferredExtension;

	private readonly IEnumerable<string> otherExtensions;

	public AssetFileNameExtensionAttribute(string preferredExtension, params string[] otherExtensions)
	{
	}
}
