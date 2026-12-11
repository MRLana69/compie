using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class LegendaryPrefabConfig
	{
		public GameObject Prefab;

		public int MinimumTimeSec;

		public int MaximumTimeSec;

		public int TriggerDistance;

		public int SeenDistance;

		public int VisibleOffset;
	}
}
