namespace SYBO.Subway
{
	public class SmoothFloat
	{
		private float _velocity;

		public float Value { get; set; }

		public float Target { get; set; }

		public float Duration { get; set; }

		public void Update()
		{
		}

		public static implicit operator float(SmoothFloat source)
		{
			return 0f;
		}

		public static implicit operator SmoothFloat(float source)
		{
			return null;
		}
	}
}
