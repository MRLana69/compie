using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class QualityToggle : MonoBehaviour
	{
		[SerializeField]
		private QualityFeature _feature;

		[SerializeField]
		private GameObject _unsupported;

		[SerializeField]
		private GameObject _supported;

		private void Awake()
		{
		}
	}
}
