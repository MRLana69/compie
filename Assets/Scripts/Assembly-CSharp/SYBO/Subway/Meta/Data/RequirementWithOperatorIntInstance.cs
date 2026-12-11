namespace SYBO.Subway.Meta.Data
{
	public abstract class RequirementWithOperatorIntInstance : RequirementWithOperatorInstance<int>
	{
		protected RequirementWithOperatorIntInstance(string rawValue, RequirementOperation operation)
			: base((string)null, RequirementOperation.Equal)
		{
		}

		protected override int Convert(string rawValue)
		{
			return 0;
		}

		protected override bool Compare(int source)
		{
			return false;
		}
	}
}
