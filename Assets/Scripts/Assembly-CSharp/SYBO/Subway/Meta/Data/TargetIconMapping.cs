using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TargetIconMapping
	{
		[DataMember]
		[EnumAsString]
		public MissionTarget Target;

		[DataMember]
		public string Icon;
	}
}
