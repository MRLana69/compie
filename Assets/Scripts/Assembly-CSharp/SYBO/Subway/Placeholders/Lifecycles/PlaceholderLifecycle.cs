using SYBO.Subway.Placeholders.PrefabProviders;
using UnityEngine;

namespace SYBO.Subway.Placeholders.Lifecycles
{
	[ExecuteInEditMode]
	public class PlaceholderLifecycle : MonoBehaviour
	{
		protected bool _initialized;

		protected PlaceholderPrefabProviderBase _prefabProvider;

		protected Placeholder _placeholder;

		public Placeholder Placeholder => null;

		protected void Awake()
		{
		}

		protected virtual void InitializeCheck()
		{
		}

		protected virtual void Initialize()
		{
		}

		public void SpawnInstancesEditor()
		{
		}

		public void DespawnInstancesEditor()
		{
		}

		public void Spawn()
		{
		}

		public void Despawn()
		{
		}

		protected virtual void DespawnInstances()
		{
		}

		protected void Activate()
		{
		}

		protected void Deactivate()
		{
		}

		private void OnValidate()
		{
		}
	}
}
