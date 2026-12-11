using System;
using SYBO.RunnerCore.Powers;

namespace SYBO.Subway
{
	[Serializable]
	public class WeightedPowerConfig : IWeightedElement
	{
		public PowerConfig PowerConfig;

		public int Weight;

		int IWeightedElement.Weight => 0;
	}
}
