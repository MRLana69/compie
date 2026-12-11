namespace SYBO.Subway
{
	public class SmoothInt
	{
		private float _velocity;

		public int Value { get; set; }

		public int Target { get; set; }

		public float Duration { get; set; }

		public int Update()
		{
			return 0;
		}

		public static implicit operator int(SmoothInt source)
		{
			return 0;
		}

		public static implicit operator SmoothInt(int source)
		{
			return null;
		}
	}
}
