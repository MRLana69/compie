using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public interface IRewardWidget
	{
		void SetData(RewardItemData rewardItemData);

		void SetRenderElements(Camera renderCamera, Transform modelRoot);

		void Cleanup();
	}
}
