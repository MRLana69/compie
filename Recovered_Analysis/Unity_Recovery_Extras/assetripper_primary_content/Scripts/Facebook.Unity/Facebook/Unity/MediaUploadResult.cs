namespace Facebook.Unity;

internal class MediaUploadResult : ResultBase, IMediaUploadResult, IResult
{
	public string MediaId { get; private set; }

	internal MediaUploadResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
