using SYBO.CrossPromo.Data;

namespace SYBO.CrossPromo.Analytics;

public class Impression : ImpressionData
{
	public string Id;

	private Impression()
	{
	}

	public Impression(ImpressionData data)
	{
	}

	public Impression(DeepLinkData dl)
	{
	}
}
