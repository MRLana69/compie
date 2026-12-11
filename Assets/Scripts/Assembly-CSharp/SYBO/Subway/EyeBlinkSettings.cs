using System;

namespace SYBO.Subway
{
	[Serializable]
	public class EyeBlinkSettings
	{
		public bool Enable;

		public float BlinkDuration;

		public float MinTimeBetweenBlinks;

		public float MaxTimeBetweenBlinks;
	}
}
