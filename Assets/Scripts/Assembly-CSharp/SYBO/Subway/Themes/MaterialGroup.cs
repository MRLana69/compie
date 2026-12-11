using System;
using UnityEngine;

namespace SYBO.Subway.Themes
{
	[Serializable]
	public class MaterialGroup
	{
		[HideInInspector]
		public string Name;

		public Material HighPerformance;

		public Material MediumPerformance;

		public Material LowPerformance;
	}
}
