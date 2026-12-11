namespace UnityEngine.Rendering;

public sealed class GraphicsSettings : Object
{
	public static bool lightsUseLinearIntensity => false;

	private static ScriptableObject INTERNAL_currentRenderPipeline => null;

	public static RenderPipelineAsset currentRenderPipeline => null;
}
