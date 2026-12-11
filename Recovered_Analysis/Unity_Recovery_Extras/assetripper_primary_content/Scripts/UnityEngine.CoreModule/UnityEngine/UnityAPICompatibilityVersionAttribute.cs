using System;

namespace UnityEngine;

public class UnityAPICompatibilityVersionAttribute : Attribute
{
	private string _version;

	private string[] _configurationAssembliesHashes;

	public UnityAPICompatibilityVersionAttribute(string version, string[] configurationAssembliesHashes)
	{
	}
}
