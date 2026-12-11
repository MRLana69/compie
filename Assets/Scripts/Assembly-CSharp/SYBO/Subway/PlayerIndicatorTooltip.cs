using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class PlayerIndicatorTooltip : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _nameText;

		[SerializeField]
		private TextMeshProUGUI _scoreText;

		private ChallengeMetaPlayer _player;

		public void ToggleToolTip(ChallengeMetaPlayer challengeMetaPlayer, GameObject root)
		{
		}

		public void Hide()
		{
		}
	}
}
