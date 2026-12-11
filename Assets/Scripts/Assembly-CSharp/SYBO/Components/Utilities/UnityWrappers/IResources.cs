namespace SYBO.Components.Utilities.UnityWrappers
{
	public interface IResources
	{
		TextFileContent ReadAllText(string filePath);

		TextFileContent[] ReadAllTextForAllTextAssets(string directoryPath);

		void UnloadUnusedAssets();
	}
}
