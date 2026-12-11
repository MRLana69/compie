using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class AngleCoordinatesData
	{
		[Required]
		public float X;

		[Required]
		public float Y;
	}
}
