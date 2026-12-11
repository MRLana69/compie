using System.Collections.Generic;

namespace SYBO.Common.Visuals
{
	public class QualityPlatformSupportAndroid : IQualityPlatformSupport
	{
		private enum AndroidQualityCategory
		{
			HighPerformanceDevice = 0
		}

		private Dictionary<QualityFeature, AndroidQualityCategory> _qualityFeatureCategory;

		private Dictionary<AndroidQualityCategory, bool> _qualityCategorySupport;

		public void Initialize()
		{
		}

		public bool IsSupported(QualityFeature feature)
		{
			return false;
		}
	}
}
