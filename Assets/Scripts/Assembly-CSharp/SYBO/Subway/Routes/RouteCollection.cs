using System.Collections.Generic;
using SYBO.Common.Utilities;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public class RouteCollection
	{
		private List<Route> _routes;

		private bool _hasAddedRouteSinceUpdate;

		public List<Route> Routes => null;

		public RouteCollection(RouteManager routeManager)
		{
		}

		public void Add(Route route)
		{
		}

		private int SortRoutes(Route aRoute, Route bRoute)
		{
			return 0;
		}

		public void Remove(Route route)
		{
		}

		public void RemoveAll()
		{
		}

		public Route GetRouteContainingPoint(Vector3 gamePosition)
		{
			return null;
		}

		public Route GetRouteContainingBounds(Bounds bounds)
		{
			return null;
		}

		public void Update(float characterGamePositionZ, SyboRandom random)
		{
		}

		private void DrawBounds(Bounds bounds)
		{
		}

		private void DrawBounds(Bounds bounds, Color color)
		{
		}

		private void DrawBounds(Bounds bounds, Color color, float duration)
		{
		}

		private void DrawBounds(Bounds bounds, Transform theTransform, Color color, float duration = 0f)
		{
		}

		private void DrawBoundsInternal(Bounds bounds, Transform theTransform, Color color, float duration = 0f)
		{
		}
	}
}
