namespace SYBO.Subway.Meta.Merger
{
	public class UpgradesModelMerger : ModelMerger<UpgradesModel>
	{
		public override void MergeInner(UpgradesModel source, UpgradesModel other, MergeGameSnapshot gameSnapshot)
		{
		}

		private ActiveModifierEntry ValueGetter(ActiveModifierEntry a, ActiveModifierEntry b)
		{
			return null;
		}
	}
}
