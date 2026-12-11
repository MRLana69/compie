using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseRewardWidget : MonoBehaviour, IRewardWidget
	{
		[SerializeField]
		private TextMeshProUGUI _numberText;

		public TextMeshProUGUI NumberText => null;

		public abstract void SetData(RewardItemData rewardItemData);

		public abstract void SetRenderElements(Camera renderCamera, Transform modelRoot);

		public abstract void Cleanup();
	}
}
