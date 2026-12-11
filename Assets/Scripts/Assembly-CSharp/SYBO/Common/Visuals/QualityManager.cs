using System.Collections.Generic;
using SYBO.Components.Utilities;

namespace SYBO.Common.Visuals
{
	public class QualityManager : SingletonMonoBehaviour<QualityManager>
	{
		private List<QualityFeature> _prewarmParticleSystems;

		private IQualityPlatformSupport _platformSupport;

		protected override void SubclassInitialize()
		{
		}

		public bool IsSupported(QualityFeature feature)
		{
			return false;
		}

		public bool PrewarmParticleSystems(QualityFeature feature)
		{
			return false;
		}
	}
}
