using SYBO.Common;
using UnityEngine;

[CreateAssetMenu]
public class ThemedAssetType : ScriptableObjectWithName
{
	[SerializeField]
	private Bounds _bounds;

	[SerializeField]
	private int _preloadAmount;

	public int PreloadAmount => 0;

	public virtual Bounds GetBounds()
	{
		return default;
	}

	public static Bounds GetDefaultWorldBounds(ThemedAssetType assetOrNull, Transform parent)
	{
		return default;
	}
}
