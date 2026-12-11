using SYBO.Components.UI;
using SYBO.CrossPromo.Data;
using SYBO.CrossPromo.Loaders;
using SYBO.Subway.Meta.Data;
using UnityEngine.Video;

namespace SYBO.Subway
{
	public class CrossPromoStateInfo : StateInfo
	{
		private const string AppId = "subwaysurfers";

		public RendererData<VideoPlayer> VideoData;

		public RendererData<SYBO.CrossPromo.Loaders.ImageLoader> ImageData;

		public string VideoPreviewImageUrl;

		public string VideoPreviewImageKey;

		public bool AutoPlay;

		public bool AllowReplay;

		public CrossPromotionPopupEntry Entry;

		public bool IsVideo => false;

		public bool IsImage => false;

		public bool IsAddressableVideoPreview => false;

		private ImpressionData AsImpressionData()
		{
			return null;
		}

		public CrossPromoData ToCrossPromoData()
		{
			return null;
		}
	}
}
