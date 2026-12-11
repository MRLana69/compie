using SYBO.Subway.Promotion;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

public class MultiboardPromotionEntryView : MonoBehaviour
{
	[SerializeField]
	private HorizontalLayout _currencyContainer;

	[SerializeField]
	private UISprite _spriteCurrency;

	[SerializeField]
	private UILabel _labelCost;

	[SerializeField]
	private UILabel _labelTitle;

	[SerializeField]
	private RenderTextureObject _starObject;

	[SerializeField]
	private UITexture _boardTexture;

	[SerializeField]
	private UIWidget _widgetStroke;

	[SerializeField]
	private UIWidget _widgetBackdrop;

	[SerializeField]
	private UISprite _spriteBackground;

	[SerializeField]
	private UISprite _spriteFlash;

	[SerializeField]
	private UISprite _spriteFlare1;

	[SerializeField]
	private UISprite _spriteFlare2;

	[SerializeField]
	private UISprite _spriteFlare3;

	[SerializeField]
	private UISprite _spriteFlare4;

	private MultiBoardBundlePromotionEntry _entry;

	public void Init(MultiBoardBundlePromotionEntry entry)
	{
	}
}
