using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class EyeFocusSettings
	{
		public bool Enable;

		public int EyeMaterialIndex;

		public Vector2 FocusAreaSize;

		public Vector2 TextureOffsetLimit;

		public Vector2 OutOfFocusOffsetDecrease;

		public float FocusShiftDuration;

		public float MaxTimeBetweenShifts;

		public float MinTimeBetweenShifts;
	}
}
