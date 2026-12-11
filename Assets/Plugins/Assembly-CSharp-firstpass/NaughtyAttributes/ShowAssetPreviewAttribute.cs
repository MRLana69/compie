namespace NaughtyAttributes
{
	public class ShowAssetPreviewAttribute : DrawerAttribute
	{
		private int width;

		private int height;

		public int Width => 0;

		public int Height => 0;

		public ShowAssetPreviewAttribute(int width = 64, int height = 64)
		{
		}
	}
}
