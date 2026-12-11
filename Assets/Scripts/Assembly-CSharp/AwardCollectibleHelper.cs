using UnityEngine;

public class AwardCollectibleHelper : MonoBehaviour
{
	[SerializeField]
	private UISprite _itemIconSprite;

	[SerializeField]
	private GameObject _completeIcon;

	[SerializeField]
	private GameObject _glitterOverlay;

	[SerializeField]
	private UISprite _background;

	[SerializeField]
	private GameObject _socialLockOverlay;

	[SerializeField]
	private GameObject _glowElement;

	private const string GLOW_LOOP_ANIMATION = "MainCanGlow";

	private const string GLOW_SHORT_ANIMATION = "MainCanGlowShort";

	private static readonly Color32 SOCIAL_LOCK_CAN_COLOR;

	public void SetupAwardCollectible(string backgroundToUse, string itemIconName, bool useGlitter, bool isItemCollected = false, bool animateStars = false)
	{
	}

	public void AddSocialLockCanOverlay(bool socialLock)
	{
	}

	public void ActivateCanGlow(bool active)
	{
	}

	public void ChangeCanColorForSocialLock(bool socialLock)
	{
	}
}
