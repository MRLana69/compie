using System;
using JetBrains.Annotations;
using UnityEngine;

[Obsolete]
public class DayHelper : MonoBehaviour
{
	[UsedImplicitly]
	public enum DayType
	{
		NotSet = 0,
		Regular = 1,
		LastDay = 2
	}

	[SerializeField]
	private DayType _dayType;

	[SerializeField]
	private UILabel _dayLabel;

	[SerializeField]
	private UILabel _rewardLabel;

	[SerializeField]
	private UILabel _checkBackLabel;

	[SerializeField]
	private UISprite _checkMark;

	[SerializeField]
	private UISprite _divider;

	[SerializeField]
	private UISprite _backgroundInactive;

	[SerializeField]
	private UISprite _backgroundActive;

	[SerializeField]
	private UISprite _checkbackBackground;

	[SerializeField]
	private UISprite[] _gradientEffectSprites;

	[SerializeField]
	private UISprite _glowEffect;

	[SerializeField]
	private bool _forceActive;

	[SerializeField]
	private bool _unlockColors;

	private Color32 _inactiveDayColor;

	private Color32 _activeDayColor;

	private Color32 _inactiveDayShadowColor;

	private Color32 _activeDayShadowColor;

	private Color32 _inactiveRewardColor;

	private Color32 _activeRewardColor;

	private Color32 _inactiveRewardShadowColor;

	private Color32 _activeRewardShadowColor;

	private Color32 _inactiveLastDayDayColor;

	private Color32 _activeLastDayDayColor;

	private Color32 _inactiveLastDayDayShadowColor;

	private Color32 _activeLastDayDayShadowColor;

	private Color32 _inactiveLastDayRewardShadowColor;

	private Color32 _activeLastDayRewardShadowColor;

	private Color32 _activeLastDayBackgroundColor;

	private Color32 _inactiveLastDayBackgroundColor;

	private Color32 _activeLastDayGradientColor;

	private Color32 _inactiveLastDayGradientColor;

	private Color32 _activeLastDayGlow;

	private Color32 _inactiveLastDayGlow;

	private int _dayIndex;

	public void Init(int dayIndex)
	{
	}

	public void RefreshDay()
	{
	}
}
