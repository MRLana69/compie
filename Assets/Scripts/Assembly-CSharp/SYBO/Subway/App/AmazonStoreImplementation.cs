namespace SYBO.Subway.App
{
	internal class AmazonStoreImplementation : AbstractStoreImplementation
	{
		private const string AmazonReviewUrl = "http://www.amazon.com/review/create-review/ref=cm_cr_dp_wrt_btm?ie=UTF8&asin=B009UX2YAC";

		private const string AmazonStoreUrl = "http://www.amazon.com/gp/mas/dl/android?p=com.kiloo.subwaysurf";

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
