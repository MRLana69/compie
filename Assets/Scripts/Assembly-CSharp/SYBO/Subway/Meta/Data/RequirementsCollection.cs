using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class RequirementsCollection
	{
		[DataMember]
		[IgnoreIfDefault]
		public RequirementData[] Data;

		[DataMember]
		[IgnoreIfDefault]
		[EnumAsString]
		public RequirementOperation Operator;

		[NonSerialized]
		public AbstractRequirementInstance[] RequirementsInstances;

		public T Get<T>() where T : AbstractRequirementInstance
		{
			return null;
		}

		public RequirementData GetByType(RequirementType type)
		{
			return null;
		}

		public bool Validate()
		{
			return false;
		}
	}
}
