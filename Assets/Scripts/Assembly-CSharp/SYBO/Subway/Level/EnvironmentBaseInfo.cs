using System;
using System.Collections.Generic;

namespace SYBO.Subway.Level
{
	public class EnvironmentBaseInfo : IEquatable<EnvironmentBaseInfo>
	{
		public readonly EnvironmentBaseKind EnvironmentBaseKind;

		public readonly int LengthInBlocks;

		public static readonly EnvironmentBaseInfo Tracks0;

		public static readonly EnvironmentBaseInfo Tracks1;

		public static readonly EnvironmentBaseInfo Tracks1ShadowMid;

		public static readonly EnvironmentBaseInfo Tracks1ShortShadowStart;

		public static readonly EnvironmentBaseInfo Tracks1ShortShadowEnd;

		public static readonly EnvironmentBaseInfo Tracks2;

		public static readonly EnvironmentBaseInfo Tracks2ShadowMid;

		public static readonly EnvironmentBaseInfo Tracks2ShortShadowStart;

		public static readonly EnvironmentBaseInfo Tracks2ShortShadowEnd;

		public static readonly EnvironmentBaseInfo Tracks3;

		public static readonly EnvironmentBaseInfo Tracks3ShadowStart;

		public static readonly EnvironmentBaseInfo Tracks3ShadowMid;

		public static readonly EnvironmentBaseInfo Tracks3ShadowEnd;

		public static readonly EnvironmentBaseInfo Tracks3ShortShadowStart;

		public static readonly EnvironmentBaseInfo Tracks3ShortShadowEnd;

		public static readonly EnvironmentBaseInfo Tracks3Gates;

		public static readonly EnvironmentBaseInfo Tracks3GatesShadow;

		public static readonly EnvironmentBaseInfo Tracks3Special;

		private static readonly Dictionary<EnvironmentBaseInfo, string> AllGroundKinds;

		public EnvironmentBaseInfo(EnvironmentBaseKind environmentBaseType, int lengthInBlocks)
		{
		}

		public static bool operator ==(EnvironmentBaseInfo c1, EnvironmentBaseInfo c2)
		{
			return false;
		}

		public static bool operator !=(EnvironmentBaseInfo c1, EnvironmentBaseInfo c2)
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

		public bool Equals(EnvironmentBaseInfo other)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public static string GetName(EnvironmentBaseInfo groundInfo)
		{
			return null;
		}
	}
}
