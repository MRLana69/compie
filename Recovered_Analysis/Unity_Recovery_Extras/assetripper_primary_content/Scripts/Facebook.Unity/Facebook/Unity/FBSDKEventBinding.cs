using System.Collections.Generic;

namespace Facebook.Unity;

public class FBSDKEventBinding
{
	private string pathType;

	private List<string> parameters;

	public string eventName { get; set; }

	public string eventType { get; set; }

	public string appVersion { get; set; }

	public List<FBSDKCodelessPathComponent> path { get; set; }

	public FBSDKEventBinding(Dictionary<string, object> dict)
	{
	}
}
