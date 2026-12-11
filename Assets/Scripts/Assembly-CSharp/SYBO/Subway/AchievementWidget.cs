using System;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AchievementWidget : UIRecycleScrollingElement
	{
		private const string CanGlowFadeOut = "canGlowFadeOut";

		private const string AchievementTargetFormat = "<color=#{0}>{1}</color>";

		private const string CompleteTextId = "complete";

		public Action<Achievement> OnAchievementCollected;

		[SerializeField]
		private Color _achievementTargetColor;

		[SerializeField]
		private Color _widgetColorFlatBlue;

		[SerializeField]
		private Color _widgetColorLightBlue;

		[SerializeField]
		private Color _widgetColorGreen;

		[Space]
		[SerializeField]
		private Image _currentTierColorImage;

		[SerializeField]
		private Color _flatBlueColor;

		[SerializeField]
		private Color _lightBlueColor;

		[SerializeField]
		private Color _flatPurpleColor;

		[SerializeField]
		private Color _lightPurpleColor;

		[SerializeField]
		private Color _greenColor;

		[Space]
		[SerializeField]
		private Sprite[] _currentTierSprite;

		[SerializeField]
		private Animator _iconAnimator;

		[SerializeField]
		private Animator _sparkleAnimator;

		[SerializeField]
		private Animator _canGlowFadeAnimator;

		[SerializeField]
		private TextMeshProUGUI _title;

		[SerializeField]
		private TextMeshProUGUI _description;

		[SerializeField]
		private TextMeshProUGUI _progressBarText;

		[SerializeField]
		private TextMeshProUGUI _keyRewardText;

		[SerializeField]
		private Image _widgetBg;

		[SerializeField]
		private RectTransform _canGlowFade;

		[SerializeField]
		private GameObject _progressbarGrouping;

		[SerializeField]
		private GameObject _lootboxTargetGrouping;

		[Space]
		[SerializeField]
		private Image _currentTierIcon;

		[SerializeField]
		private GameObject _currentTierCheckmark;

		[SerializeField]
		private GameObject _currentTierSocialLock;

		[Space]
		[SerializeField]
		private Image[] _tierCompletedMarkers;

		[SerializeField]
		private Image[] _tierMarkersBgGlow;

		[Space]
		[SerializeField]
		private ProgressBar _progressBar;

		[SerializeField]
		private GameObject _collectRewardButtonObject;

		[SerializeField]
		private GameObject _connectToFacebookButtonObject;

		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		private int _currentTier;

		protected Achievement Achievement { get; private set; }

		public InGameNotificationInstance InGameNotificationInstance => null;

		public void BuildAchievement(Achievement achievement, Camera renderCamera)
		{
		}

		private void Clear()
		{
		}

		protected virtual void UpdateInfo()
		{
		}

		protected void UpdateSharedInfo()
		{
		}

		protected void SetupWidgetAsComplete()
		{
		}

		protected void SetupWidgetAsTierComplete()
		{
		}

		protected void SetupWidgetAsTierIncomplete()
		{
		}

		public void HandleOnCollectButtonClicked()
		{
		}

		public override void CleanupElement()
		{
		}

		private void UpdateInGameNotification()
		{
		}
	}
}
