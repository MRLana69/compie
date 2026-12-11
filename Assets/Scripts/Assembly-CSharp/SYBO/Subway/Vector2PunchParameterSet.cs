using System;
using DG.Tweening;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class Vector2PunchParameterSet : TweenPunchParameterSet<Vector2>
	{
		public Tweener DOPunchScale()
		{
			return null;
		}
	}
}
