namespace SYBO.Subway.Meta
{
	public class IAPPurchaseErrors
	{
		public static PurchaseError Unknown;

		public static PurchaseError DuplicateTransaction;

		public static PurchaseError PaymentDeclined;

		public static PurchaseError ProductNotFoundInStore;

		public static PurchaseError PurchasingUnavailable;

		public static PurchaseError SignatureInvalid;

		public static PurchaseError UserCancelled;

		public static PurchaseError ExistingPurchasePending;

		public static PurchaseError IAPDisabled;

		public static PurchaseError NetworkDisabled;

		public static PurchaseError ProductNotAvailableForPurchase;

		public static PurchaseError NetworkLost;

		public static PurchaseError BadRequest;

		public static PurchaseError Unauthorized;

		public static PurchaseError PaymentRequired;

		public static PurchaseError Forbidden;

		public static PurchaseError NotFound;

		public static PurchaseError InternalServerError;

		public static PurchaseError UnknownValidationError;

		public static PurchaseError Undefined;

		public static PurchaseError Conflict;
	}
}
