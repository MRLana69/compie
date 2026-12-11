namespace NaughtyAttributes
{
	public class MaxValueAttribute : ValidatorAttribute
	{
		private float maxValue;

		public float MaxValue => 0f;

		public MaxValueAttribute(float maxValue)
		{
		}

		public MaxValueAttribute(int maxValue)
		{
		}
	}
}
