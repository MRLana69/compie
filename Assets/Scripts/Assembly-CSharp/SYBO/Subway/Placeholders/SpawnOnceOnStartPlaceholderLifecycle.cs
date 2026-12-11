using SYBO.Subway.Placeholders.Lifecycles;
using SYBO.Subway.Placeholders.PrefabProviders;

namespace SYBO.Subway.Placeholders
{
	public class SpawnOnceOnStartPlaceholderLifecycle : PlaceholderLifecycle
	{
		protected void Start()
		{
		}

		private void SpawnInstances(bool spawnInChildrenLifecycles = false)
		{
		}

		protected virtual void SpawnInstances(PlaceholderPrefabProviderBase prefabProvider, bool spawnInChildrenLifecycles = false)
		{
		}
	}
}
