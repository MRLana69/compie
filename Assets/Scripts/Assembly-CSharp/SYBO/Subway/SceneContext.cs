using UnityEngine;

namespace SYBO.Subway
{
	public class SceneContext : MonoBehaviour
	{
		[SerializeField]
		private GameObject _container;

		[SerializeField]
		private string _sceneName;

		private bool _activated;

		public string SceneName => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public bool Activate()
		{
			return false;
		}
	}
}
