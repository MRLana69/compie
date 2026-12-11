using System.Collections;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class HoverboardChallengeSuccessBanner : ChallengeSuccessBanner
	{
		[SerializeField]
		private SYBOButton _buyHoverboardButton;

		[SerializeField]
		private RectTransform _noBoardsTooltipAnchor;

		[SerializeField]
		private string _tooltipLocalizationKey;

		[SerializeField]
		private float _tooltipDisplayDelay;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public override void SetData(ChallengeUIData challengeUIData)
		{
		}

		private void OnHoverboardButtonClicked()
		{
		}

		private IEnumerator WaitAndShowTooltip()
		{
			return null;
		}
	}
}
