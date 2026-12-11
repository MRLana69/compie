using System;
using SYBO.Subway.Routes.Builders;

namespace SYBO.Subway.Routes
{
	[Serializable]
	public class DeterministicRouteBuilder : DefaultRouteBuilder
	{
		private int _midSectionIndex;

		protected override RouteSection GetNextSectionPrefab()
		{
			return null;
		}

		protected override bool CanSpawnSection(RouteSection section)
		{
			return false;
		}
	}
}
