namespace SYBO.Ads.Services;

public class BaseServiceResponse
{
	public long ElapsedTimeMS { get; set; }

	public int Id { get; set; }

	public ResponseStatus Status { get; set; }
}
