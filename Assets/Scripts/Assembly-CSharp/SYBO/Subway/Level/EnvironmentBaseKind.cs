namespace SYBO.Subway.Level
{
	public struct EnvironmentBaseKind
	{
		public readonly EnvironmentBaseType Type;

		public readonly EnvironmentBaseShadowSequence ShadowSequence;

		public readonly int NumTracks;

		public static readonly EnvironmentBaseKind None;

		public static readonly EnvironmentBaseKind Empty;

		public static readonly EnvironmentBaseKind Tracks0;

		public static readonly EnvironmentBaseKind Tracks1;

		public static readonly EnvironmentBaseKind Tracks1ShadowStart;

		public static readonly EnvironmentBaseKind Tracks1ShadowMid;

		public static readonly EnvironmentBaseKind Tracks1ShadowEnd;

		public static readonly EnvironmentBaseKind Tracks2;

		public static readonly EnvironmentBaseKind Tracks2ShadowStart;

		public static readonly EnvironmentBaseKind Tracks2ShadowMid;

		public static readonly EnvironmentBaseKind Tracks2ShadowEnd;

		public static readonly EnvironmentBaseKind Tracks3;

		public static readonly EnvironmentBaseKind Tracks3ShadowStart;

		public static readonly EnvironmentBaseKind Tracks3ShadowMid;

		public static readonly EnvironmentBaseKind Tracks3ShadowEnd;

		public static readonly EnvironmentBaseKind Tracks3Gates;

		public static readonly EnvironmentBaseKind Tracks3GatesShadow;

		public static readonly EnvironmentBaseKind Tracks3Special;

		private EnvironmentBaseKind(EnvironmentBaseType envBaseType, EnvironmentBaseShadowSequence shadowSequence, int numTracks)
		{
			Type = EnvironmentBaseType.None;
			ShadowSequence = EnvironmentBaseShadowSequence.None;
			NumTracks = 0;
		}

		public static bool operator ==(EnvironmentBaseKind c1, EnvironmentBaseKind c2)
		{
			return false;
		}

		public static bool operator !=(EnvironmentBaseKind c1, EnvironmentBaseKind c2)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object other)
		{
			return false;
		}

		public bool Equals(EnvironmentBaseKind other)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
