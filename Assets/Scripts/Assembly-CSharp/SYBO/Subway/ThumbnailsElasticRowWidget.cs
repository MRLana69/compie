using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThumbnailsElasticRowWidget : MonoBehaviour
	{
		private const string RewardHolderPrefix = "reward_";

		[SerializeField]
		private Transform _rewardsRoot;

		[SerializeField]
		private BaseRewardWidget _rewardPrefab;

		[SerializeField]
		private ThumbnailsContainerColorReceiver _colorReceiver;

		private List<BaseRewardWidget> _rewardItemWidgets;

		private List<RewardItemData> _items;

		private Camera _renderCamera;

		private Transform _modelRoot;

		private List<TextMeshProUGUI> _rewardTexts;

		public void SetData(List<RewardItemData> items)
		{
		}

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		private void Refresh()
		{
		}

		public void Cleanup()
		{
		}
	}
}
