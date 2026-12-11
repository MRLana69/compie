using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class TimerColorData : ColorData
	{
		public Color Background;

		public Color TimeColor;

		public Color EndsInTimeColor;

		public Color ClockColor;
	}
}
