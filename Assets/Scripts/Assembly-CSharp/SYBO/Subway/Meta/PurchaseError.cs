namespace SYBO.Subway.Meta
{
	public class PurchaseError
	{
		public static PurchaseError None;

		public static PurchaseError InsuffientFunds;

		public static PurchaseError AlreadyPurchased;

		public static PurchaseError ProductNotFound;

		public string Id;

		public string HeaderLocalizationKey;

		public string DescriptionLocalizationKey;

		public int ErrorInternalCode;

		public override string ToString()
		{
			return null;
		}

		public string GetInternalCodeFormatted()
		{
			return null;
		}
	}
}
