public class Layers
{
	public readonly int Default;

	public readonly int Hit;

	public readonly int Unremovable;

	public readonly int Character;

	public readonly int Guard;

	public readonly int Pickup;

	public readonly int Coin;

	public readonly int Background;

	public readonly int TutorialTrigger;

	public readonly int TrackEvent;

	public readonly int TrackEventTrigger;

	public readonly int SkateparkSetPiece;

	public readonly int Ramp;

	public readonly int LoadScreenLayer;

	public readonly int _3DGUI;

	public readonly int _3DCLIP;

	public readonly int _RENDERTEXTURE;

	public readonly int CELEBRATION;

	public readonly int _2DGUI;

	public readonly int _2DOVERLAY;

	public readonly int _2DOVERLAYCLIP;

	public readonly int _3DOVERLAY;

	private static Layers _instance;

	public static Layers Instance => null;

	private Layers()
	{
	}

	private static int FindLayer(string name)
	{
		return 0;
	}

	public static void Init()
	{
	}
}
