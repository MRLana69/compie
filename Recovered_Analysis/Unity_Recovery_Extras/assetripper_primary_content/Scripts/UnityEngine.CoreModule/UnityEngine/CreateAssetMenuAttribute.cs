using System;

namespace UnityEngine;

public sealed class CreateAssetMenuAttribute : Attribute
{
	public string menuName { set; }

	public string fileName { set; }

	public int order { set; }
}
