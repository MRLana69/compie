namespace SYBO.Subway.Meta
{
	public enum PromoCodeResultCode
	{
		Success = 0,
		AlreadyRedeemed = 1,
		BadRequest = 2,
		NonSupported = 3,
		Expired = 4,
		NotFound = 5,
		ServerUnavailable = 6,
		Unknown = 100
	}
}
