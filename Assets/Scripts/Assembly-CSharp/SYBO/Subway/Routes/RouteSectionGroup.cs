using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public class RouteSectionGroup : MonoBehaviour
	{
		[SerializeField]
		private List<WeightedRouteSection> _routeSections;

		public List<WeightedRouteSection> RouteSections => null;
	}
}
