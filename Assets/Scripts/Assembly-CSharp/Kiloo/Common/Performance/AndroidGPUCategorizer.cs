using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Kiloo.Common.Performance
{
	public static class AndroidGPUCategorizer
	{
		public delegate void UknownGPUHandler(string gpuName);

		private const string GPU_SCORES_PATH = "Kiloo/Performance/AndroidGPUScores";

		private static Dictionary<string, int> _gpuScores;

		private static bool _isInitialized;

		[CompilerGenerated]
		private static UknownGPUHandler m__unknownGPUHandler;

		public static int gpuScore { get; private set; }

		public static GPUCategory gpuCategory { get; private set; }

		public static string gpuInfo => null;

		private static event UknownGPUHandler _unknownGPUHandler
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static bool IsSupportedOnPlatform()
		{
			return false;
		}

		public static void Initialize(CategoryThresholds thresholds, UknownGPUHandler unknownGPUHandler = null)
		{
		}

		public static void CalculateGpuCaterogy(CategoryThresholds thresholds)
		{
		}

		private static Dictionary<string, int> LoadGPUScores()
		{
			return null;
		}

		private static GPUCategory GetCategory(Dictionary<string, int> gpuToScore, CategoryThresholds thresholds, UknownGPUHandler unknownGPUHandler)
		{
			return GPUCategory.Unknown;
		}

		private static string GetTrimmedGPUName()
		{
			return null;
		}

		private static GPUCategory GetCategoryFromScore(int score, CategoryThresholds thresholds)
		{
			return GPUCategory.Unknown;
		}
	}
}
