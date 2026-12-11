namespace System.Text;

[Serializable]
public abstract class DecoderFallback
{
	internal bool bIsMicrosoftBestFitFallback;

	private static DecoderFallback replacementFallback;

	private static DecoderFallback exceptionFallback;

	private static object s_InternalSyncObject;

	private static object InternalSyncObject => null;

	public static DecoderFallback ReplacementFallback => null;

	public static DecoderFallback ExceptionFallback => null;

	public abstract int MaxCharCount { get; }

	public abstract DecoderFallbackBuffer CreateFallbackBuffer();
}
