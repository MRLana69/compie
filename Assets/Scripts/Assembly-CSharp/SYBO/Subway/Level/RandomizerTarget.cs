using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class RandomizerTarget : Selector
	{
		[SerializeField]
		private List<GameObject> Targets;

		public override void PerformSelection(List<GameObject> objectsToVisit)
		{
		}
	}
}
