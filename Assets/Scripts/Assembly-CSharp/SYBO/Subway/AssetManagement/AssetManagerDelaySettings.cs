namespace SYBO.Subway.AssetManagement
{
	public class AssetManagerDelaySettings
	{
		public int Min;

		public int Max;

		public bool IsValid()
		{
			return false;
		}

		public int GetDelay()
		{
			return 0;
		}
	}
}
