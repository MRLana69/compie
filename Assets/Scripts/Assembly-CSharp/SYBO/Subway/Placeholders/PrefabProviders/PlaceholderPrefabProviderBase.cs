using System.Collections.Generic;
using SYBO.Subway.Themes;
using UnityEngine;

namespace SYBO.Subway.Placeholders.PrefabProviders
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public abstract class PlaceholderPrefabProviderBase : MonoBehaviour
	{
		protected bool _initialized;

		private ThemeManager _themeManager;

		protected List<Transform> _prefabsToSpawn;

		internal List<Transform> PrefabsToSpawn => null;

		internal abstract int PrefabCount { get; }

		private void Awake()
		{
		}

		protected virtual void InitializeCheck()
		{
		}

		protected virtual void Initialize()
		{
		}

		internal abstract void Evaluate();

		internal abstract Transform GetPrefab(int prefabIndex);

		internal Transform GetThemedPrefab(Transform prefabTransform)
		{
			return null;
		}
	}
}
