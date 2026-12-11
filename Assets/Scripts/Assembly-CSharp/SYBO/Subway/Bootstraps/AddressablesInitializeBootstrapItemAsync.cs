using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class AddressablesInitializeBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "AddressablesInitializeBootstrapItemAsync";

		private string[] _spriteAtlasKeys;

		private const string ShaderVariantsKey = "common_shader_variants";

		private AbstractAssetLoaderGroup _preloadedAssetsLoader;

		protected override Task RefreshImplementation()
		{
			return null;
		}

		private void HandlePreloadRequestSuccess(AssetRequest obj)
		{
		}

		private void HandlePreloadRequestError(AssetRequest obj)
		{
		}

		private void PrewarmShaders(ShaderVariantCollection variantCollection)
		{
		}

		private void HandleShaderVariantsError()
		{
		}
	}
}
