using System;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class EnvironmentInfo
	{
		public readonly EnvironmentKind Kind;

		public readonly bool HasStartEnd;

		public readonly bool HasSides;

		public readonly bool UseSameVariationPerSequence;

		public readonly bool UseSameVariationForSides;

		public readonly int MaxMidPieceCount;

		public readonly int MidPieceLengthInBlocks;

		public readonly int StartEndPieceLengthInBlocks;

		public static int DefaultMaxMidPieceCount;

		public static int DefaultMidPieceLengthInBlocks;

		public static int DefaultMaxMidLengthInBlocks;

		public static readonly EnvironmentInfo None;

		public static readonly EnvironmentInfo Empty;

		public static readonly EnvironmentInfo FillersLow;

		public static readonly EnvironmentInfo FillersMedium;

		public static readonly EnvironmentInfo FillersHigh;

		public static readonly EnvironmentInfo Gates;

		public static readonly EnvironmentInfo Tube;

		public static readonly EnvironmentInfo Pillars;

		public static readonly EnvironmentInfo Station;

		public static readonly EnvironmentInfo Epic;

		public static readonly EnvironmentInfo[] All;

		public int MidPieceLength => 0;

		public int StartEndPieceLength => 0;

		public int MinLengthInBlocks => 0;

		public int LengthMin => 0;

		public int MidLengthMax => 0;

		public int MaxLengthInBlocks => 0;

		public int MaxLength => 0;

		public EnvironmentInfo(EnvironmentKind envKind, bool hasStartEnd, bool hasSides, bool useSameVariationPerSequence, bool useSameVariationForSides, int maxMidPieceCount, int lengthMidPieceInBlocks, int lengthStartEndPieceInBlocks)
		{
		}

		public int GetSequenceLengthInBlocks(EnvironmentSequence sequence)
		{
			return 0;
		}

		public static EnvironmentInfo GetByKind(EnvironmentKind envKind)
		{
			return null;
		}
	}
}
