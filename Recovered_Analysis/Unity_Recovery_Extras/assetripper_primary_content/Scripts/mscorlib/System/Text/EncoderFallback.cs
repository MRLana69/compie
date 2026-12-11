namespace System.Text;

[Serializable]
public abstract class EncoderFallback
{
	internal bool bIsMicrosoftBestFitFallback;

	private static EncoderFallback replacementFallback;

	private static EncoderFallback exceptionFallback;

	private static object s_InternalSyncObject;

	private static object InternalSyncObject => null;

	public static EncoderFallback ReplacementFallback => null;

	public static EncoderFallback ExceptionFallback => null;

	public abstract int MaxCharCount { get; }

	public abstract EncoderFallbackBuffer CreateFallbackBuffer();
}
