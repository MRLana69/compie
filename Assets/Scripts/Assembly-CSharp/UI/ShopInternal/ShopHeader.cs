using SYBO.Subway.Info;
using UI.RenderTexture;
using UnityEngine;

namespace UI.ShopInternal
{
	public class ShopHeader : MonoBehaviour
	{
		public class ShopHeaderPayload
		{
			public string headerText;

			public SegmentDivider.SegmentDividerPayload segmentDividerPayload;

			public bool showBoomBot;

			public Characters.CharacterId headerCharacter;
		}

		[SerializeField]
		private UILabel _headerLabel;

		[SerializeField]
		private TrickyHeaderRenderTextureSetup _trickyRenderTextureSetup;

		[SerializeField]
		private KingHeaderRenderTextureSetup _kingRenderTextureSetup;

		[SerializeField]
		private YutaniHeaderRenderTextureSetup _yutaniRenderTextureSetup;

		[SerializeField]
		private SegmentDivider _segmentDividerPrefab;

		[SerializeField]
		private BoomBotBanner _boomBotBannerSection;

		private SegmentDivider _segmentDivider;

		public void Setup(ShopHeaderPayload payload)
		{
		}

		private void SetupSegmentDivider(SegmentDivider.SegmentDividerPayload payload)
		{
		}
	}
}
