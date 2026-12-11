using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace SYBO.Subway
{
	public class SceneManager
	{
		private List<SceneContext> _contexts;

		public void RegisterContext(SceneContext context)
		{
		}

		public void UnregisterContext(SceneContext context)
		{
		}

		public Task Unload(string sceneName)
		{
			return null;
		}

		public Task Load(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Additive)
		{
			return null;
		}

		public Task LoadAndActivate(string sceneName)
		{
			return null;
		}

		public void Activate(string sceneName)
		{
		}

		public void SetAsUnityActiveScene(string sceneName)
		{
		}

		public void ActivateContexts()
		{
		}
	}
}
