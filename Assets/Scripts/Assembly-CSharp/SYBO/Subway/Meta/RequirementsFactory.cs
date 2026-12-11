using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementsFactory
	{
		private static AbstractRequirementInstance[] Empty;

		private static EmptyRequirementInstance EmptyRequirement;

		private static SyboRandom Random;

		private static Dictionary<Type, AbstractRequirementInstance> _cachedTypes;

		public static bool Validate(RequirementsCollection collection, bool defaultValue)
		{
			return false;
		}

		public static void Populate(RequirementsCollection collection)
		{
		}

		private static AbstractRequirementInstance GetCached<T>() where T : new()
		{
			return null;
		}

		private static AbstractRequirementInstance Generate(RequirementData data)
		{
			return null;
		}
	}
}
