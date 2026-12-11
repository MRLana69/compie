using System.Collections.Generic;

namespace SYBO.Common.Visuals
{
	public class QualityPlatformSupportWSA : IQualityPlatformSupport
	{
		private enum WSAQualityCategory
		{
			HighPerformanceDevice = 0
		}

		private Dictionary<QualityFeature, WSAQualityCategory> _qualityFeatureCategory;

		private Dictionary<WSAQualityCategory, bool> _qualityCategorySupport;

		public void Initialize()
		{
		}

		public bool IsSupported(QualityFeature feature)
		{
			return false;
		}
	}
}
