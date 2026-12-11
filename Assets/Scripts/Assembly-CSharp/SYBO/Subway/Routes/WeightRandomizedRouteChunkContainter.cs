using System;

namespace SYBO.Subway.Routes
{
	[Serializable]
	public class WeightRandomizedRouteChunkContainter : WeightRandomizedPrefabContainter<WeightedRouteChunk, RouteChunk>
	{
		public int GetMaxLength()
		{
			return 0;
		}

		public int GetMinLength()
		{
			return 0;
		}
	}
}
