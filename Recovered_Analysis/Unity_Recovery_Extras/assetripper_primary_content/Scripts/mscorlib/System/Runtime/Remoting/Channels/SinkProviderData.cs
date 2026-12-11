using System.Collections;

namespace System.Runtime.Remoting.Channels;

public class SinkProviderData
{
	private string sinkName;

	private ArrayList children;

	private Hashtable properties;

	public IList Children => null;

	public IDictionary Properties => null;

	public SinkProviderData(string name)
	{
	}
}
