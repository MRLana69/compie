namespace SYBO.Subway.AssetManagement
{
	public interface IAssetClient
	{
		string Identifier { get; set; }

		object Owner { get; set; }

		void OnAssetLoadSuccess(AssetRequest request);

		void OnAssetLoadError(AssetRequest request);
	}
}
