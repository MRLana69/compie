using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class ProfileImageLoaderWidget : MonoBehaviour
	{
		[SerializeField]
		private TextureLoader _assetLoader;

		[SerializeField]
		private string _meImageId;

		[SerializeField]
		private List<string> _fallbackImages;

		private MetaPlayer _metaPlayer;

		public void SetData(MetaPlayer metaPlayer, bool doLoad = true)
		{
		}

		private void LoadImage()
		{
		}

		private string GetFallbackImage()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		public void ReleaseImageLoad()
		{
		}
	}
}
