using System.Collections;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	public class BootstrapsLoader : MonoBehaviour
	{
		[SerializeField]
		private BootstrapAsync _bootstrapsPrefab;

		[SerializeField]
		private ViewConfig _loadingViewConfig;

		private BootstrapItemStateInfoAsync _loadingSliceContext;

		private BootstrapAsync bootstrap;

		private IEnumerator Start()
		{
			return null;
		}

		private void OnFirstBootStrapComplete()
		{
		}

		private void StartLoadingSlice()
		{
		}
	}
}
