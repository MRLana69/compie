namespace SYBO.Components.Utilities.IO
{
	public class PersistentDataPathUtility
	{
		public string ParentPath { get; private set; }

		public PersistentDataPathUtility()
		{
		}

		public PersistentDataPathUtility(string fullPath)
		{
		}

		public string GetStorageLocationDirectory(string subdirectory)
		{
			return null;
		}

		public string CreateStorageLocation(string subdirectory, string filename)
		{
			return null;
		}

		public bool DeleteStorageLocation(string subdirectory)
		{
			return false;
		}
	}
}
