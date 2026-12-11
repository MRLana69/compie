using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class StagesIndicatorWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _label;

		[SerializeField]
		private ImageLoader _imageLoader;

		[SerializeField]
		private ImageLoader _characterImageLoader;

		[SerializeField]
		private GameObject _imageRoot;

		[SerializeField]
		private GameObject _characterImageRoot;

		private ChallengeInstanceData _challengeInstance;

		private const string CompleteStagesKey = "ui.challengeCity.stages_reward";

		private const string OwnedKey = "ui.challengeCity.owned_reward";

		private bool _showImage;

		public void Initialize(ChallengeInstanceData challengeInstance, bool showImage = true)
		{
		}

		public void UpdateVisuals()
		{
		}

		private void SetImage(RewardItemData finalReward, bool wasAvailable, string stagesImage)
		{
		}

		private void SetLabel(RewardItemData finalReward)
		{
		}
	}
}
