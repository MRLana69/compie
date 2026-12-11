namespace SYBO.Components.Utilities.UnityWrappers
{
	public class ResourcesWrapper : IResources
	{
		TextFileContent IResources.ReadAllText(string filePath)
		{
			return default;
		}

		TextFileContent[] IResources.ReadAllTextForAllTextAssets(string directoryPath)
		{
			return null;
		}

		void IResources.UnloadUnusedAssets()
		{
		}
	}
}
