namespace NaughtyAttributes
{
	public class MinMaxSliderAttribute : DrawerAttribute
	{
		private float minValue;

		private float maxValue;

		public float MinValue => 0f;

		public float MaxValue => 0f;

		public MinMaxSliderAttribute(float minValue, float maxValue)
		{
		}
	}
}
