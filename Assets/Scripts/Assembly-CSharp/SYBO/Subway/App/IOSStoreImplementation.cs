namespace SYBO.Subway.App
{
	internal class IOSStoreImplementation : AbstractStoreImplementation
	{
		private const string IosStoreUrl = "http://itunes.apple.com/app/subway-surfers/id512939461";

		private const string IosReviewUrl = "itms-apps://itunes.apple.com/app/id512939461";

		public override void OpenStore()
		{
		}

		public override void OpenForReview()
		{
		}

		public override bool HasAvailableUpdate()
		{
			return false;
		}

		public override void StartUpdate()
		{
		}
	}
}
