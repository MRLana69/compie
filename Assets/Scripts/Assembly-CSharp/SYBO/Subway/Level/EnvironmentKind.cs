using System;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class EnvironmentKind
	{
		public const string FieldPatternType = "_type";

		[SerializeField]
		private EnvironmentType _type;

		[SerializeField]
		private EnvironmentDensity _density;

		public static readonly EnvironmentKind Empty;

		public static readonly EnvironmentKind FillersLow;

		public static readonly EnvironmentKind FillersMedium;

		public static readonly EnvironmentKind FillersHigh;

		public static readonly EnvironmentKind Gates;

		public static readonly EnvironmentKind Tube;

		public static readonly EnvironmentKind Pillars;

		public static readonly EnvironmentKind Station;

		public static readonly EnvironmentKind Epic;

		public static readonly EnvironmentKind[] All;

		public static readonly EnvironmentKind[] AllUnconstrained;

		public static readonly EnvironmentKind[] AllWithSplitPieces;

		public EnvironmentType Type => EnvironmentType.None;

		public EnvironmentDensity Density => EnvironmentDensity.Default;

		public bool IsRepeatable => false;

		public static EnvironmentKind None => null;

		public EnvironmentKind(EnvironmentType type, EnvironmentDensity density)
		{
		}

		public static bool operator ==(EnvironmentKind c1, EnvironmentKind c2)
		{
			return false;
		}

		public static bool operator !=(EnvironmentKind c1, EnvironmentKind c2)
		{
			return false;
		}

		public override bool Equals(object other)
		{
			return false;
		}

		public bool Equals(EnvironmentKind other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		public EnvironmentKind GetValidated()
		{
			return null;
		}

		public static bool IsValidDensity(EnvironmentKind envKind)
		{
			return false;
		}

		public static EnvironmentDensity GetDefaultDensity(EnvironmentType envType)
		{
			return EnvironmentDensity.Default;
		}
	}
}
