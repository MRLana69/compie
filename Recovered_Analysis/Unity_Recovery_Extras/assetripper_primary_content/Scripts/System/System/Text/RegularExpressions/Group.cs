using System.Runtime.Serialization;

namespace System.Text.RegularExpressions;

[Serializable]
public class Group : Capture
{
	internal static Group _emptygroup;

	internal int[] _caps;

	internal int _capcount;

	internal CaptureCollection _capcoll;

	[OptionalField]
	internal string _name;

	public bool Success => false;

	internal Group(string text, int[] caps, int capcount, string name)
		: base(null, 0, 0)
	{
	}

	internal Group()
		: base(null, 0, 0)
	{
	}
}
