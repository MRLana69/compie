namespace SYBO.Subway.Meta.Data
{
	public abstract class RequirementIntArrayInstance : RequirementArrayInstance<int>
	{
		protected RequirementIntArrayInstance(string rawValue, RequirementOperation operation)
			: base((string)null, RequirementOperation.Equal)
		{
		}

		protected override int[] Convert(string rawValue)
		{
			return null;
		}

		protected override bool Compare(int source)
		{
			return false;
		}

		private bool CompareValue(int target, int source)
		{
			return false;
		}
	}
}
