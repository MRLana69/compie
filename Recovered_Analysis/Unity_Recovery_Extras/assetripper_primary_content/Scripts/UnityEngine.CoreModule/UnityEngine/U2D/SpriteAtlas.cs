using UnityEngine.Bindings;

namespace UnityEngine.U2D;

[UnityEngine.Bindings.NativeType]
public class SpriteAtlas : Object
{
	public bool isVariant
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public string tag => null;

	public int spriteCount => 0;

	public bool CanBindTo(Sprite sprite)
	{
		return false;
	}

	public Sprite GetSprite(string name)
	{
		return null;
	}

	public int GetSprites(Sprite[] sprites)
	{
		return 0;
	}

	public int GetSprites(Sprite[] sprites, string name)
	{
		return 0;
	}

	private int GetSpritesScripting(Sprite[] sprites)
	{
		return 0;
	}

	private int GetSpritesWithNameScripting(Sprite[] sprites, string name)
	{
		return 0;
	}
}
