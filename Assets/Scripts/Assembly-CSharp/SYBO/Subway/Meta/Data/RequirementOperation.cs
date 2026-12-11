using System;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public enum RequirementOperation
	{
		Equal = 0,
		NonEqual = 1,
		Greater = 2,
		Lower = 3,
		GreaterEqual = 4,
		LowerEqual = 5,
		Not = 6,
		And = 7,
		Or = 8
	}
}
