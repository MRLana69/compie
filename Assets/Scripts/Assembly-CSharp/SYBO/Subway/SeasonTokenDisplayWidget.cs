using System.Collections;
using System.Text;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonTokenDisplayWidget : MonoBehaviour
	{
		private const char TokenSeparator = '/';

		private const string SlideOutAnimation = "TokenSlideOut";

		private const string SlideInAnimation = "TokenSlideIn";

		[SerializeField]
		private SeasonHuntTokenImageLoader _seasonHuntImage;

		[SerializeField]
		private GameObject _seasonHuntGroup;

		[SerializeField]
		private TMP_Text _seasonHuntText;

		[SerializeField]
		private CanvasGroup _progressTextGroup;

		[SerializeField]
		private CanvasGroup _timeGatedGroup;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private Animation _rotationGlowAnimation;

		[SerializeField]
		private float _slideOutDelay;

		[SerializeField]
		private bool _debug;

		private readonly StringBuilder _scoreStringBuilder;

		private int oldProgress;

		private void OnEnable()
		{
		}

		public void UpdateSeasonHuntDisplay(bool isPickup)
		{
		}

		private void SetTimeGated(SeasonHunt hunt)
		{
		}

		private void AnimateDisplay(SeasonHunt hunt)
		{
		}

		private IEnumerator AnimateInOut(SeasonHunt hunt)
		{
			return null;
		}

		private void UpdateText(SeasonHunt seasonHunt, bool isPickup, bool isShowingAfterAnimation = false)
		{
		}

		private void UpdateToken(string tokenId)
		{
		}
	}
}
