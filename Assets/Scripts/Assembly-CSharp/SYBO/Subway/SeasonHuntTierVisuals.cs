using System;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class SeasonHuntTierVisuals
	{
		public SeasonHuntTierVisualState State;

		public SeasonHuntTierLabel Label;

		public GameObject[] Elements;

		public void SetActive(bool enabled)
		{
		}

		public void UpdateLabel(SeasonHuntTier tier)
		{
		}
	}
}
