using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class AnimationConstraint : IWeightedElement
	{
		[SerializeField]
		private string _clip;

		[SerializeField]
		private int _weight;

		public string Clip
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int Weight
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}
	}
}
