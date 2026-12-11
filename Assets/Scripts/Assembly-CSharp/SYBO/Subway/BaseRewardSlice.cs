using SYBO.Components.UI;

namespace SYBO.Subway
{
	public abstract class BaseRewardSlice : Slice
	{
		protected RewardSliceStateInfo _stateInfo;

		public override void PrepareShow()
		{
		}

		public override void UpdateContext()
		{
		}

		protected abstract void SetData(RewardSliceStateInfo stateInfo);

		protected virtual void CloseView()
		{
		}
	}
}
