namespace SYBO.Subway.UI
{
	public abstract class SimpleTooltip<T> : TooltipPrefab where T : TooltipData
	{
		protected T TooltipData;

		public override string ContextName => null;

		public override string TooltipId => null;

		public override TooltipLocation Location => TooltipLocation.Other;

		protected virtual void OnInitialize(T data)
		{
		}

		public sealed override void Initialize(TooltipData data)
		{
		}
	}
}
