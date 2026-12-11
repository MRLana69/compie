namespace NaughtyAttributes
{
	public class SliderAttribute : DrawerAttribute
	{
		private float minValue;

		private float maxValue;

		public float MinValue => 0f;

		public float MaxValue => 0f;

		public SliderAttribute(float minValue, float maxValue)
		{
		}

		public SliderAttribute(int minValue, int maxValue)
		{
		}
	}
}
