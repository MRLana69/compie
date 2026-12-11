using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MissionData
	{
		[EnumAsString]
		[Required]
		public MissionTarget Target;

		[EnumAsString]
		public MissionCondition Condition;

		[Required]
		public int Goal;
	}
}
