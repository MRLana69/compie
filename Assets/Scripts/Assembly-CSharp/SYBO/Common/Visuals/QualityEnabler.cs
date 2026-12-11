using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class QualityEnabler : MonoBehaviour
	{
		[SerializeField]
		private QualityFeature _feature;

		public QualityFeature Feature => QualityFeature.None;

		private void OnEnable()
		{
		}

		public void ApplyQuality()
		{
		}
	}
}
