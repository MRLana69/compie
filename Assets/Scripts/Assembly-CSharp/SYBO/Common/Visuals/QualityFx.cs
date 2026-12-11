using System;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	[Serializable]
	public class QualityFx
	{
		[SerializeField]
		private QualityFeature _feature;

		[SerializeField]
		private MonoBehaviour _unsupportedPrefab;

		[SerializeField]
		private MonoBehaviour _supportedPrefab;

		public T InstantiateEffect<T>() where T : MonoBehaviour
		{
			return null;
		}

		public T InstantiateEffect<T>(Vector3 position, Quaternion rotation) where T : MonoBehaviour
		{
			return null;
		}

		private T InstantiateInternal<T>(T prefab, Vector3 position, Quaternion rotation) where T : MonoBehaviour
		{
			return null;
		}
	}
}
