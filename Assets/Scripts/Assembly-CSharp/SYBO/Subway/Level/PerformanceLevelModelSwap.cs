using SYBO.Common.Utilities;
using SYBO.Subway.Themes;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class PerformanceLevelModelSwap : MonoBehaviour
	{
		public PerformanceLevelModelInfo performanceLevelModel;

		private bool _initialized;

		private bool _swapEvaluated;

		private MeshFilter _meshFilter;

		private Renderer _renderer;

		private ThemeManager _themeManager;

		private void InitializeCheck()
		{
		}

		private void Start()
		{
		}

		public void SwapMaterials()
		{
		}

		private bool SwapMaterials(DeviceInfo.PerformanceLevel perfLevel)
		{
			return false;
		}

		private bool UpdateModel(ModelInfo meshInfo)
		{
			return false;
		}
	}
}
