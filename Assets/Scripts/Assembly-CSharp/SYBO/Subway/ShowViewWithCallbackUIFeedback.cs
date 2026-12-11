namespace SYBO.Subway
{
	public class ShowViewWithCallbackUIFeedback : UIEnqueueFeedback
	{
		private string _viewConfigId;

		private StateInfoWithCallbacks _data;

		public ShowViewWithCallbackUIFeedback(StateInfoWithCallbacks data, string viewConfigId)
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
