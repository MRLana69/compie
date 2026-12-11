using SYBO.Components.Utilities;
using UnityEngine;

public class PerformanceLevelShaderSwapPrefab : MonoBehaviour, IPrefabBehaviour
{
	[SerializeField]
	private Renderer _renderer;

	[SerializeField]
	private Shader _swapShader;

	[SerializeField]
	private DeviceInfo.PerformanceLevel _minPerformanceLevelForSwap;

	public void Initialize()
	{
	}
}
