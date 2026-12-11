using UnityEngine;

namespace SYBO.Common
{
	public class SingletonInScenes : MonoBehaviour
	{
		private static SingletonInScenes _instance;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
