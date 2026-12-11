using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public abstract class BaseActiveReviveBonus
	{
		private ReviveData _reviveData;

		public float ReviveTimeoutOverride => 0f;

		public float ReviveDelayBeforeInputOverride => 0f;

		public abstract bool HasBonus { get; }

		public abstract bool HasMultipleRewards { get; }

		protected BaseActiveReviveBonus(ReviveData reviveData)
		{
		}
	}
}
