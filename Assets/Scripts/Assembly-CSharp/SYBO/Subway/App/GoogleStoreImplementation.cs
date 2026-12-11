namespace SYBO.Subway.App
{
	internal class GoogleStoreImplementation : AbstractStoreImplementation
	{
		private const string GoogleStoreUrl = "https://play.google.com/store/apps/details?id=com.kiloo.subwaysurf";

		private const string GoogleReviewUrl = "market://details?id=com.kiloo.subwaysurf";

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
