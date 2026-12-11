using SYBO.CrossPromo.Loaders;
using UnityEngine;

namespace SYBO.CrossPromo.Data;

public class ImageDataTexture : ImageData
{
	public Texture2D Texture;

	protected override void PrepareInternal(ImageLoader loader)
	{
	}
}
