using UI.RenderTexture;
using UnityEngine;

public class BoomBotBanner : MonoBehaviour
{
	[SerializeField]
	private UILabel _boomBotHeader;

	[SerializeField]
	private UILabel _boomBotSubHeader;

	[SerializeField]
	private UISprite _boomBotDividerLine;

	[SerializeField]
	private UISprite _boomBotBackground;

	[SerializeField]
	private FirstPurchaseBonusRenderTextureSetup _boombotRenderTextureSetup;

	private bool _bannerSetup;

	public void Setup()
	{
	}

	private void SetupBasic()
	{
	}
}
