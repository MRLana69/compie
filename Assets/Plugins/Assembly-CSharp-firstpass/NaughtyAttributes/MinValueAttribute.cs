namespace NaughtyAttributes
{
	public class MinValueAttribute : ValidatorAttribute
	{
		private float minValue;

		public float MinValue => 0f;

		public MinValueAttribute(float minValue)
		{
		}

		public MinValueAttribute(int minValue)
		{
		}
	}
}
