using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;

namespace SYBO.Subway
{
	[Serializable]
	public class RunHint : IComparable<RunHint>
	{
		[EnumAsString]
		[DataMember]
		public RunHintCondition Condition;

		[DataMember]
		public string TextKey;

		[DataMember]
		public string VisualId;

		[DataMember]
		public int Priority;

		public object Context { get; set; }

		public int CompareTo(RunHint other)
		{
			return 0;
		}
	}
}
