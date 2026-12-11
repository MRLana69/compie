using System;

namespace SYBO.Subway
{
	[Serializable]
	public class LayoutCellSize
	{
		public static readonly LayoutCellSize Size3x1;

		public static readonly LayoutCellSize Size1x1;

		public uint SizeX;

		public uint SizeY;

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
