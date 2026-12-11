using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class ProgressVisualStateElements
	{
		public ProgressVisualState State;

		public GameObject[] Elements;

		public void SetActive(bool enabled)
		{
		}
	}
}
