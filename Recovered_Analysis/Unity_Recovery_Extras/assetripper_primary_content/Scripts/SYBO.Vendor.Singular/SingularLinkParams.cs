using System;
using Newtonsoft.Json;

[Serializable]
public class SingularLinkParams
{
	private string _deeplink;

	private string _passthrough;

	private bool _isDeferred;

	[JsonProperty]
	public string Deeplink => null;
}
