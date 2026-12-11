using System.Collections.Generic;

namespace Facebook.Unity;

public class FBSDKCodelessPathComponent
{
	public string className { get; set; }

	public string text { set; }

	public string hint { set; }

	public string desc { set; }

	public string tag { set; }

	public long index { set; }

	public long section { set; }

	public long row { set; }

	public long matchBitmask { set; }

	public FBSDKCodelessPathComponent(Dictionary<string, object> dict)
	{
	}
}
