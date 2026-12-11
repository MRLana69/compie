using System.Collections;
using TopRun;
using UnityEngine;

public class TopRunPlayerCell : MonoBehaviour
{
	[SerializeField]
	private UITexture _picture;

	[SerializeField]
	private UILabel _name;

	[SerializeField]
	private UISprite _medal;

	[SerializeField]
	private UISprite _glow;

	[SerializeField]
	private UISprite _flag;

	[SerializeField]
	private UISprite _shadow;

	[SerializeField]
	private UILabel _score;

	[SerializeField]
	private UISprite _background;

	[SerializeField]
	private UISprite _competitorIcon;

	[SerializeField]
	private AudioClip _medalAnimationSound;

	public Texture dummyImage;

	private bool isLocalUser;

	private IPlayer player;

	private bool useDarkColour;

	private int rank;

	private float soundVolume;

	private float soundPitch;

	private float _animationLerpFactor;

	private const int SCORE_SPACING = 10;

	private static readonly Color32 EFFECT_INITIAL_COLOR;

	private const float MEDAL_ANIMATION_TIME_OFFSET = 0.5f;

	public void InitCell(IPlayer playerT, bool useDarkColourT, int rankT, bool isLocalUserT)
	{
	}

	public bool IsLocalUser()
	{
		return false;
	}

	public void Refresh()
	{
	}

	public void AnimateMedalIfNeeded()
	{
	}

	private bool HasShownMedalForWeek(int weekNumber)
	{
		return false;
	}

	private void SetMedalForRank(int rank, string countryID)
	{
	}

	private IEnumerator AnimateMedalSprite(UISprite glowSprite, UISprite medalSprite, bool isThisWeeksResult)
	{
		return null;
	}

	private IEnumerator AnimateEffectColor(UISprite spriteToAnimate, Color color1, Color color2, float speedFactor = 1f)
	{
		return null;
	}

	private void SetBackgroundColour(bool useDark, int rank)
	{
	}

	private void ResizeNameIfNeeded()
	{
	}
}
