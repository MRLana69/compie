using System;

namespace UnityEngine.Scripting.APIUpdating;

public class MovedFromAttribute : Attribute
{
	internal MovedFromAttributeData data;

	public MovedFromAttribute(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null)
	{
	}

	public MovedFromAttribute(string sourceNamespace)
	{
	}
}
