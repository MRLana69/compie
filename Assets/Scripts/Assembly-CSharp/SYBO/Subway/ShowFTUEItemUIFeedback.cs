namespace SYBO.Subway
{
	public class ShowFTUEItemUIFeedback : UIEnqueueFeedback
	{
		private FTUEPopupItem _ftueItem;

		private StateInfoWithCallbacks _data;

		private bool _forceShow;

		public ShowFTUEItemUIFeedback(StateInfoWithCallbacks data, FTUEPopupItem ftueItem, bool forceShow = false)
		{
		}

		public override void Execute()
		{
		}

		protected override void Dismiss()
		{
		}
	}
}
