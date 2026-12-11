namespace SYBO.Subway
{
	public class SyboRandomContainer
	{
		public static readonly SyboRandomContainer Instance;

		public SyboRandom Random;

		public int RandomLaneNumber => 0;

		private SyboRandomContainer()
		{
		}
	}
}
