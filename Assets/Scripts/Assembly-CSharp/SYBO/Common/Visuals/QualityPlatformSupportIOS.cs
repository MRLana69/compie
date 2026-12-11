using System.Collections.Generic;

namespace SYBO.Common.Visuals
{
	public class QualityPlatformSupportIOS : IQualityPlatformSupport
	{
		private enum IPhoneQualityCategory
		{
			HighPerformanceDevice = 0
		}

		private bool _isInitialized;

		private Dictionary<IPhoneQualityCategory, bool> _qualityCategorySupport;

		private Dictionary<QualityFeature, IPhoneQualityCategory> _qualityFeatureCategory;

		public void Initialize()
		{
		}

		public bool IsSupported(QualityFeature feature)
		{
			return false;
		}
	}
}
